using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Tests.Integration;

public class AgendamentosEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Rota = "/api/agendamentos";

    private readonly CustomWebApplicationFactory _factory;

    public AgendamentosEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    // Cadastra uma profissional com expediente de terca (09:00-12:00),
    // um cliente e um servico de 45 min a R$ 80,00
    private async Task<(HttpClient Client, int ClienteId, int ServicoId)> PrepararProfissionalAsync(
        string nome = "Profissional Teste")
    {
        var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client, nome);

        // Expediente inserido direto no banco para o teste nao depender da rota de expediente
        await _factory.ExecutarComDbAsync(async db =>
        {
            db.Expedientes.Add(new Expediente
            {
                ProfissionalId = auth.ProfissionalId,
                DiaSemana = DayOfWeek.Tuesday,
                HoraInicio = new TimeOnly(9, 0),
                HoraFim = new TimeOnly(12, 0)
            });
            await db.SaveChangesAsync();
        });

        var clienteResponse = await client.PostAsJsonAsync("/api/clientes", new
        {
            NomeCliente = "Fernanda",
            Telefone = "(11) 99999-0000"
        });
        var cliente = await clienteResponse.Content.ReadFromJsonAsync<ClienteResponse>();

        var servicoResponse = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Manicure",
            DuracaoMinutos = 45,
            Preco = 80.00m
        });
        var servico = await servicoResponse.Content.ReadFromJsonAsync<ServicoResponse>();

        return (client, cliente!.ClienteId, servico!.ServicoId);
    }

    private static Task<HttpResponseMessage> AgendarAsync(
        HttpClient client, int clienteId, int servicoId, string horarioInicio)
    {
        return client.PostAsJsonAsync(Rota, new
        {
            ClienteId = clienteId,
            ServicoId = servicoId,
            HorarioInicio = horarioInicio
        });
    }

    private Task AlterarStatusNoBancoAsync(int agendamentoId, StatusAgendamento status)
    {
        return _factory.ExecutarComDbAsync(async db =>
        {
            var agendamento = await db.Agendamentos.FindAsync(agendamentoId);
            agendamento!.StatusAgendamento = status;
            await db.SaveChangesAsync();
        });
    }

    [Fact]
    public async Task Agendamentos_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync($"{Rota}?data=2026-11-03");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Criar_ComDadosValidos_DeveRetornar201ComFimCalculadoEPrecoCopiado()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var agendamento = await response.Content.ReadFromJsonAsync<AgendamentoResponse>();
        Assert.NotNull(agendamento);
        Assert.True(agendamento!.AgendamentoId > 0);
        Assert.Equal(clienteId, agendamento.ClienteId);
        Assert.Equal("Fernanda", agendamento.NomeCliente);
        Assert.Equal(servicoId, agendamento.ServicoId);
        Assert.Equal("Manicure", agendamento.NomeServico);
        Assert.Equal(new DateTime(2026, 11, 3, 10, 0, 0), agendamento.HorarioInicio);
        Assert.Equal(new DateTime(2026, 11, 3, 10, 45, 0), agendamento.HorarioFim);
        Assert.Equal(80.00m, agendamento.ValorAtendimento);
        Assert.Equal(StatusAgendamento.Agendado, agendamento.StatusAgendamento);
        Assert.Equal("Agendado", agendamento.StatusDescricao);
    }

    [Fact]
    public async Task Criar_ComHorarioSobreposto_DeveRetornar409()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00");

        // 10:30 comeca antes de o primeiro (10:00-10:45) terminar
        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:30:00");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var problema = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal("Horário indisponível.", problema!.Title);
        Assert.Equal("Já existe um agendamento nesse horário.", problema.Detail);
    }

    [Fact]
    public async Task Criar_ComecandoQuandoOutroTermina_DeveRetornar201()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00");

        // 10:45 e exatamente o fim do primeiro: nao ha sobreposicao (regra 1)
        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:45:00");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Criar_NoHorarioDeUmCancelado_DeveRetornar201()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        var primeiro = await (await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00"))
            .Content.ReadFromJsonAsync<AgendamentoResponse>();
        await AlterarStatusNoBancoAsync(primeiro!.AgendamentoId, StatusAgendamento.Cancelado);

        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Criar_NoHorarioDeUmFaltou_DeveRetornar409()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        var primeiro = await (await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00"))
            .Content.ReadFromJsonAsync<AgendamentoResponse>();
        await AlterarStatusNoBancoAsync(primeiro!.AgendamentoId, StatusAgendamento.Faltou);

        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T10:00:00");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Criar_ForaDoExpediente_DeveRetornar400ApontandoHorarioInicio()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        // 11:30 + 45 min = 12:15, depois do fim do expediente (12:00)
        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-03T11:30:00");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var camposComErro = json.RootElement.GetProperty("errors")
            .EnumerateObject()
            .Select(campo => campo.Name);
        Assert.Contains(camposComErro, nome =>
            nome.Equals("HorarioInicio", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("2026-11-03T10:00:00Z")]
    [InlineData("2026-11-03T10:00:00-03:00")]
    [InlineData("2026-11-03T10:00:00.000Z")]
    public async Task Criar_ComFusoHorario_DeveRetornar400ApontandoHorarioInicio(string horario)
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        var response = await AgendarAsync(client, clienteId, servicoId, horario);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var camposComErro = json.RootElement.GetProperty("errors")
            .EnumerateObject()
            .Select(campo => campo.Name);
        Assert.Contains(camposComErro, nome =>
            nome.Equals("HorarioInicio", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Criar_EmDiaSemExpediente_DeveRetornar400()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        // 04/11/2026 e quarta-feira: sem expediente
        var response = await AgendarAsync(client, clienteId, servicoId, "2026-11-04T10:00:00");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Criar_SemHorarioInicio_DeveRetornar400()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        var response = await client.PostAsJsonAsync(Rota, new
        {
            ClienteId = clienteId,
            ServicoId = servicoId
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Criar_ComClienteDeOutraProfissional_DeveRetornar400()
    {
        var (clientA, clienteIdA, _) = await PrepararProfissionalAsync("Profissional A");
        var (clientB, _, servicoIdB) = await PrepararProfissionalAsync("Profissional B");

        var response = await AgendarAsync(clientB, clienteIdA, servicoIdB, "2026-11-03T10:00:00");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Buscar_AgendamentoDeOutraProfissional_DeveRetornar404()
    {
        var (clientA, clienteIdA, servicoIdA) = await PrepararProfissionalAsync("Profissional A");
        var (clientB, _, _) = await PrepararProfissionalAsync("Profissional B");

        var agendamentoA = await (await AgendarAsync(clientA, clienteIdA, servicoIdA, "2026-11-03T10:00:00"))
            .Content.ReadFromJsonAsync<AgendamentoResponse>();

        var getProprio = await clientA.GetAsync($"{Rota}/{agendamentoA!.AgendamentoId}");
        Assert.Equal(HttpStatusCode.OK, getProprio.StatusCode);

        var getOutro = await clientB.GetAsync($"{Rota}/{agendamentoA.AgendamentoId}");
        Assert.Equal(HttpStatusCode.NotFound, getOutro.StatusCode);

        var problema = await getOutro.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal("Agendamento não encontrado.", problema!.Detail);
    }

    [Fact]
    public async Task AgendaDoDia_DeveListarApenasADataEmOrdemDeHorario()
    {
        var (client, clienteId, servicoId) = await PrepararProfissionalAsync();

        // Criados fora de ordem para conferir a ordenacao
        await AgendarAsync(client, clienteId, servicoId, "2026-11-03T11:00:00");
        await AgendarAsync(client, clienteId, servicoId, "2026-11-03T09:00:00");
        // Outra terca-feira: nao pode aparecer na agenda de 03/11
        await AgendarAsync(client, clienteId, servicoId, "2026-11-10T09:00:00");

        var response = await client.GetAsync($"{Rota}?data=2026-11-03");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var agenda = await response.Content.ReadFromJsonAsync<List<AgendamentoResponse>>();
        Assert.NotNull(agenda);
        Assert.Equal(2, agenda!.Count);
        Assert.Equal(new DateTime(2026, 11, 3, 9, 0, 0), agenda[0].HorarioInicio);
        Assert.Equal(new DateTime(2026, 11, 3, 11, 0, 0), agenda[1].HorarioInicio);
        Assert.All(agenda, a =>
        {
            Assert.Equal("Fernanda", a.NomeCliente);
            Assert.Equal("Manicure", a.NomeServico);
        });
    }

    [Fact]
    public async Task AgendaDoDia_NaoMostraAgendamentosDeOutraProfissional()
    {
        var (clientA, clienteIdA, servicoIdA) = await PrepararProfissionalAsync("Profissional A");
        var (clientB, _, _) = await PrepararProfissionalAsync("Profissional B");

        await AgendarAsync(clientA, clienteIdA, servicoIdA, "2026-11-03T10:00:00");

        var agendaB = await clientB.GetFromJsonAsync<List<AgendamentoResponse>>($"{Rota}?data=2026-11-03");

        Assert.NotNull(agendaB);
        Assert.Empty(agendaB!);
    }

    [Fact]
    public async Task AgendaDoDia_SemData_DeveRetornar400()
    {
        var (client, _, _) = await PrepararProfissionalAsync();

        var response = await client.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Criar_ComServicoDeOutraProfissional_DeveRetornar400()
    {
        var (clientA, _, servicoIdA) =
            await PrepararProfissionalAsync("Profissional A");

        var (clientB, clienteIdB, _) =
            await PrepararProfissionalAsync("Profissional B");

        using (clientA)
        using (clientB)
        {
            var response = await AgendarAsync(
                clientB,
                clienteIdB,
                servicoIdA,
                "2026-11-03T10:00:00");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Fact]
    public async Task AgendaDoDia_ComDataInvalida_DeveRetornar400()
    {
        var (client, _, _) = await PrepararProfissionalAsync();

        using (client)
        {
            var response = await client.GetAsync(
                $"{Rota}?data=2026-99-99");

            Assert.Equal(
                HttpStatusCode.BadRequest,
                response.StatusCode);
        }
    }

}