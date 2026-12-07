using System.Net;
using System.Net.Http.Json;
using AgendaAtendimentos.DTOs.Expediente;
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
}