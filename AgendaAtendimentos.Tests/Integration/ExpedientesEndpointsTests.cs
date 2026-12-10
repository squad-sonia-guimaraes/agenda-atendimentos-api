using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class ExpedientesEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Rota = "/api/expedientes";

    private readonly CustomWebApplicationFactory _factory;

    public ExpedientesEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Expediente_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Expediente_CadastrarEListar_DeveRetornar201E200()
    {
        using var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client);

        var createResponse = await client.PostAsJsonAsync(Rota, new
        {
            DiaSemana = DayOfWeek.Monday,
            HoraInicio = "08:00",
            HoraFim = "18:00"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var expediente = await createResponse.Content.ReadFromJsonAsync<ResponseExpediente>();
        Assert.NotNull(expediente);
        Assert.Equal(auth.ProfissionalId, expediente!.ProfissionalId);
        Assert.Equal(DayOfWeek.Monday, expediente.DiaSemana);
        Assert.Equal("08:00", expediente.HoraInicio);
        Assert.Equal("18:00", expediente.HoraFim);

        var listResponse = await client.GetAsync(Rota);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var lista = await listResponse.Content.ReadFromJsonAsync<List<ResponseExpediente>>();
        Assert.NotNull(lista);
        Assert.Single(lista!);
        Assert.Equal(expediente.Id, lista[0].Id);
    }

    [Fact]
    public async Task Expediente_ComHoraInicioMaiorQueFim_DeveRetornar400()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync(Rota, new
        {
            DiaSemana = DayOfWeek.Wednesday,
            HoraInicio = "18:00",
            HoraFim = "08:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Expediente_SemDiaSemana_DeveRetornar400IndicandoCampo()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync(Rota, new
        {
            HoraInicio = "08:00",
            HoraFim = "18:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("errors").TryGetProperty("DiaSemana", out _));
    }

    [Fact]
    public async Task Expediente_DeOutraProfissional_NaoApareceNaListagemERetorna404()
    {
        using var clientA = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientA, "Profissional A");

        var createResponse = await clientA.PostAsJsonAsync(Rota, new
        {
            DiaSemana = DayOfWeek.Friday,
            HoraInicio = "09:00",
            HoraFim = "12:00"
        });
        var expedienteA = await createResponse.Content.ReadFromJsonAsync<ResponseExpediente>();
        Assert.NotNull(expedienteA);

        using var clientB = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientB, "Profissional B");

        // Listagem: B nao enxerga o expediente de A
        var listaB = await clientB.GetFromJsonAsync<List<ResponseExpediente>>(Rota);
        Assert.NotNull(listaB);
        Assert.Empty(listaB!);

        // Alterar e remover: o expediente de A responde como inexistente para B
        var putResponse = await clientB.PutAsJsonAsync($"{Rota}/{expedienteA!.Id}", new
        {
            HoraInicio = "10:00",
            HoraFim = "11:00"
        });
        Assert.Equal(HttpStatusCode.NotFound, putResponse.StatusCode);

        var deleteResponse = await clientB.DeleteAsync($"{Rota}/{expedienteA.Id}");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Expediente_ComAgendamentoFuturo_BloqueiaAlteracaoQueExcluiOHorarioERemocao()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var expediente = await (await client.PostAsJsonAsync(Rota, new
        {
            DiaSemana = DayOfWeek.Tuesday,
            HoraInicio = "09:00",
            HoraFim = "12:00"
        })).Content.ReadFromJsonAsync<ResponseExpediente>();

        var cliente = await (await client.PostAsJsonAsync("/api/clientes", new
        {
            NomeCliente = "Fernanda",
            Telefone = "11999990000"
        })).Content.ReadFromJsonAsync<ClienteResponse>();

        var servico = await (await client.PostAsJsonAsync("/api/servicos", new
        {
            NomeServico = "Manicure",
            DuracaoMinutos = 45,
            Preco = 80m
        })).Content.ReadFromJsonAsync<ServicoResponse>();

        // 03/11/2026 é terça-feira e vem depois do relógio dos testes (01/11/2026)
        var agendamento = await client.PostAsJsonAsync("/api/agendamentos", new
        {
            ClienteId = cliente!.ClienteId,
            ServicoId = servico!.ServicoId,
            HorarioInicio = "2026-11-03T10:00:00"
        });
        Assert.Equal(HttpStatusCode.Created, agendamento.StatusCode);

        // 10:00-10:45 ficaria fora do novo horário 11:00-12:00
        var reduzir = await client.PutAsJsonAsync($"{Rota}/{expediente!.Id}", new
        {
            HoraInicio = "11:00",
            HoraFim = "12:00"
        });
        Assert.Equal(HttpStatusCode.Conflict, reduzir.StatusCode);

        // Novo horário que ainda cobre o agendamento é permitido
        var ajustar = await client.PutAsJsonAsync($"{Rota}/{expediente.Id}", new
        {
            HoraInicio = "10:00",
            HoraFim = "11:00"
        });
        Assert.Equal(HttpStatusCode.OK, ajustar.StatusCode);

        var remover = await client.DeleteAsync($"{Rota}/{expediente.Id}");
        Assert.Equal(HttpStatusCode.Conflict, remover.StatusCode);

        // Depois de cancelar o agendamento, a remoção é liberada
        var agendamentoId = (await agendamento.Content.ReadFromJsonAsync<AgendamentoResponse>())!.AgendamentoId;
        var cancelar = await client.PutAsJsonAsync($"/api/agendamentos/{agendamentoId}/status", new
        {
            StatusAgendamento = StatusAgendamento.Cancelado
        });
        Assert.Equal(HttpStatusCode.OK, cancelar.StatusCode);

        var removerDepois = await client.DeleteAsync($"{Rota}/{expediente.Id}");
        Assert.Equal(HttpStatusCode.NoContent, removerDepois.StatusCode);
    }
}