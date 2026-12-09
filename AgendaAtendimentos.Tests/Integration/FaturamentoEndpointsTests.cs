using System.Net;
using System.Net.Http.Json;
using AgendaAtendimentos.DTOs.Faturamento;
using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class FaturamentoEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Rota = "/api/faturamento/mensal";

    private readonly CustomWebApplicationFactory _factory;

    public FaturamentoEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ConsultarMensal_SemAutenticacao_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync($"{Rota}?mes=11&ano=2026");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 2026)]
    [InlineData(13, 2026)]
    [InlineData(-1, 2026)]
    [InlineData(11, 0)]
    [InlineData(11, 1999)]
    [InlineData(11, 3000)]
    public async Task ConsultarMensal_ComMesOuAnoInvalido_DeveRetornar400(int mes, int ano)
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.GetAsync($"{Rota}?mes={mes}&ano={ano}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConsultarMensal_SemParametros_DeveRetornar400()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConsultarMensal_DeveSomarApenasConcluidosDoMesEDaProfissional()
    {
        using var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client, "Profissional Faturamento");
        var (clienteId, servicoId) = await CriarClienteEServicoAsync(client, auth.ProfissionalId);

        // Outra profissional com um concluído no mesmo mês: não pode entrar na conta.
        using var clientOutra = _factory.CreateClient();
        var authOutra = await _factory.CadastrarEAutenticarAsync(clientOutra, "Outra Profissional");
        var (clienteOutraId, servicoOutraId) = await CriarClienteEServicoAsync(clientOutra, authOutra.ProfissionalId);

        await _factory.ExecutarComDbAsync(async db =>
        {
            db.Agendamentos.AddRange(
                // Entram na conta (Concluído em novembro/2026)
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Concluido, 100.50m, new(2026, 11, 1, 0, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Concluido, 200.00m, new(2026, 11, 30, 23, 0, 0)),

                // Não entram: status diferente de Concluído
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Faltou, 999m, new(2026, 11, 5, 10, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Cancelado, 888m, new(2026, 11, 6, 10, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Agendado, 777m, new(2026, 11, 7, 10, 0, 0)),

                // Não entram: Concluído, mas fora do mês (limites)
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Concluido, 555m, new(2026, 10, 31, 23, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Concluido, 666m, new(2026, 12, 1, 0, 0, 0)),

                // Não entra: Concluído de outra profissional
                Novo(authOutra.ProfissionalId, clienteOutraId, servicoOutraId, StatusAgendamento.Concluido, 444m, new(2026, 11, 10, 10, 0, 0)));

            await db.SaveChangesAsync();
        });

        var response = await client.GetAsync($"{Rota}?mes=11&ano=2026");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<FaturamentoMensalResponse>();
        Assert.NotNull(body);
        Assert.Equal(11, body!.Mes);
        Assert.Equal(2026, body.Ano);
        Assert.Equal(300.50m, body.ValorTotal);
        Assert.Equal(2, body.QuantidadeAtendimentosConcluidos);
    }

    [Fact]
    public async Task ConsultarMensal_SemAtendimentosConcluidos_DeveRetornar200ComZeros()
    {
        using var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client, "Profissional Sem Concluidos");
        var (clienteId, servicoId) = await CriarClienteEServicoAsync(client, auth.ProfissionalId);

        await _factory.ExecutarComDbAsync(async db =>
        {
            db.Agendamentos.AddRange(
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Faltou, 150m, new(2026, 11, 5, 10, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Cancelado, 150m, new(2026, 11, 6, 10, 0, 0)),
                Novo(auth.ProfissionalId, clienteId, servicoId, StatusAgendamento.Agendado, 150m, new(2026, 11, 7, 10, 0, 0)));

            await db.SaveChangesAsync();
        });

        var response = await client.GetAsync($"{Rota}?mes=11&ano=2026");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<FaturamentoMensalResponse>();
        Assert.NotNull(body);
        Assert.Equal(0m, body!.ValorTotal);
        Assert.Equal(0, body.QuantidadeAtendimentosConcluidos);
    }

    [Fact]
    public async Task ConsultarMensal_DeveIsolarFaturamentoPorProfissional()
    {
        using var clientA = _factory.CreateClient();
        var authA = await _factory.CadastrarEAutenticarAsync(clientA, "Profissional A Faturamento");
        var (clienteA, servicoA) = await CriarClienteEServicoAsync(clientA, authA.ProfissionalId);

        using var clientB = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientB, "Profissional B Faturamento");

        await _factory.ExecutarComDbAsync(async db =>
        {
            db.Agendamentos.Add(
                Novo(authA.ProfissionalId, clienteA, servicoA, StatusAgendamento.Concluido, 350m, new(2026, 9, 15, 10, 0, 0)));

            await db.SaveChangesAsync();
        });

        var respostaA = await clientA.GetFromJsonAsync<FaturamentoMensalResponse>($"{Rota}?mes=9&ano=2026");
        var respostaB = await clientB.GetFromJsonAsync<FaturamentoMensalResponse>($"{Rota}?mes=9&ano=2026");

        Assert.NotNull(respostaA);
        Assert.Equal(350m, respostaA!.ValorTotal);
        Assert.Equal(1, respostaA.QuantidadeAtendimentosConcluidos);

        Assert.NotNull(respostaB);
        Assert.Equal(0m, respostaB!.ValorTotal);
        Assert.Equal(0, respostaB.QuantidadeAtendimentosConcluidos);
    }

    // Cria o serviço pela API e o cliente direto no banco (agendamento exige os dois).
    private async Task<(int ClienteId, int ServicoId)> CriarClienteEServicoAsync(
        HttpClient client,
        int profissionalId)
    {
        var servicoResp = await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = $"Serviço {Guid.NewGuid():N}".Substring(0, 20),
            DuracaoMinutos = 30,
            Preco = 100m
        });
        servicoResp.EnsureSuccessStatusCode();
        var servico = (await servicoResp.Content.ReadFromJsonAsync<ServicoResponse>())!;

        var clienteId = 0;
        await _factory.ExecutarComDbAsync(async db =>
        {
            var cliente = new Cliente
            {
                ProfissionalId = profissionalId,
                NomeCliente = "Cliente Teste",
                Telefone = "11999999999"
            };
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();
            clienteId = cliente.ClienteId;
        });

        return (clienteId, servico.ServicoId);
    }

    private static Agendamento Novo(
        int profissionalId,
        int clienteId,
        int servicoId,
        StatusAgendamento status,
        decimal valor,
        DateTime inicio) => new()
    {
        ProfissionalId = profissionalId,
        ClienteId = clienteId,
        ServicoId = servicoId,
        HorarioInicio = inicio,
        HorarioFim = inicio.AddMinutes(30),
        ValorAtendimento = valor,
        StatusAgendamento = status
    };
}
