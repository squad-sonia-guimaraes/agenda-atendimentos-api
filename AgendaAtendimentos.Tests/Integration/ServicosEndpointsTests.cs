using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class ServicosEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ServicosEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task EndpointsServicos_SemAutenticacao_DevemRetornar401()
    {
        using var client = _factory.CreateClient();

        var getResponse = await client.GetAsync("/api/servicos");
        var postResponse = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Corte",
            DuracaoMinutos = 30,
            Preco = 50m
        });

        Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
    }

    [Fact]
    public async Task Cadastrar_ComDadosValidos_DeveRetornar201EFormatoEsperado()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Limpeza de Pele",
            DuracaoMinutos = 60,
            Preco = 120.50m
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<ServicoResponse>();
        Assert.NotNull(body);
        Assert.True(body!.ServicoId > 0);
        Assert.Equal("Limpeza de Pele", body.NomeServico);
        Assert.Equal(60, body.DuracaoMinutos);
        Assert.Equal(120.50m, body.Preco);
    }

    [Theory]
    [InlineData("A", 30, 50, "NomeServico")]
    [InlineData("   ", 30, 50, "NomeServico")]
    [InlineData("Massagem", 4, 50, "DuracaoMinutos")]
    [InlineData("Massagem", 12, 50, "DuracaoMinutos")]
    [InlineData("Massagem", 30, -10, "Preco")]
    public async Task Cadastrar_ComDadoInvalido_DeveRetornar400ApontandoCampo(
        string nome,
        int duracao,
        decimal preco,
        string campoEsperado)
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = nome,
            DuracaoMinutos = duracao,
            Preco = preco
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = json.GetProperty("errors");
        Assert.True(errors.TryGetProperty(campoEsperado, out var campoErros));
        Assert.True(campoErros.GetArrayLength() > 0);
    }

    [Fact]
    public async Task ListarBuscarEAtualizar_DeveIsolarServicosPorProfissional()
    {
        using var clientA = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientA, "Profissional A");

        using var clientB = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientB, "Profissional B");

        var createResponse = await clientA.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Hidratação Capilar",
            DuracaoMinutos = 45,
            Preco = 90m
        });
        createResponse.EnsureSuccessStatusCode();
        var criado = (await createResponse.Content.ReadFromJsonAsync<ServicoResponse>())!;

        var listaA = await clientA.GetFromJsonAsync<List<ServicoResponse>>("/api/servicos");
        var listaB = await clientB.GetFromJsonAsync<List<ServicoResponse>>("/api/servicos");

        Assert.NotNull(listaA);
        Assert.Contains(listaA!, s => s.ServicoId == criado.ServicoId);
        Assert.NotNull(listaB);
        Assert.DoesNotContain(listaB!, s => s.ServicoId == criado.ServicoId);

        var buscaOutroProfissional = await clientB.GetAsync($"/api/servicos/{criado.ServicoId}");
        Assert.Equal(HttpStatusCode.NotFound, buscaOutroProfissional.StatusCode);

        var updateResponse = await clientA.PutAsJsonAsync($"/api/servicos/{criado.ServicoId}", new
        {
            NomeServico = "Hidratação Profunda",
            DuracaoMinutos = 60,
            Preco = 110m
        });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var atualizado = (await updateResponse.Content.ReadFromJsonAsync<ServicoResponse>())!;
        Assert.Equal("Hidratação Profunda", atualizado.NomeServico);
        Assert.Equal(60, atualizado.DuracaoMinutos);
        Assert.Equal(110m, atualizado.Preco);
    }

    [Fact]
    public async Task Excluir_QuandoSemAgendamentos_DeveRetornar204_EQuandoComAgendamentos_DeveRetornar409()
    {
        using var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client, "Profissional Exclusão");

        var semAgendamentoResp = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Serviço Sem Agenda",
            DuracaoMinutos = 15,
            Preco = 40m
        });
        var servicoSemAgenda = (await semAgendamentoResp.Content.ReadFromJsonAsync<ServicoResponse>())!;

        var deleteOk = await client.DeleteAsync($"/api/servicos/{servicoSemAgenda.ServicoId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteOk.StatusCode);

        var comAgendamentoResp = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Serviço Com Agenda",
            DuracaoMinutos = 30,
            Preco = 80m
        });
        var servicoComAgenda = (await comAgendamentoResp.Content.ReadFromJsonAsync<ServicoResponse>())!;

        await _factory.ExecutarComDbAsync(async db =>
        {
            var cliente = new Cliente
            {
                ProfissionalId = auth.ProfissionalId,
                NomeCliente = "Cliente Teste",
                Telefone = "11999999999"
            };
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();

            db.Agendamentos.Add(new Agendamento
            {
                ProfissionalId = auth.ProfissionalId,
                ClienteId = cliente.ClienteId,
                ServicoId = servicoComAgenda.ServicoId,
                HorarioInicio = new DateTime(2026, 12, 20, 10, 0, 0),
                HorarioFim = new DateTime(2026, 12, 20, 10, 30, 0),
                ValorAtendimento = servicoComAgenda.Preco,
                StatusAgendamento = StatusAgendamento.Agendado
            });
            await db.SaveChangesAsync();
        });

        var deleteBloqueado = await client.DeleteAsync($"/api/servicos/{servicoComAgenda.ServicoId}");
        Assert.Equal(HttpStatusCode.Conflict, deleteBloqueado.StatusCode);
    }
}
