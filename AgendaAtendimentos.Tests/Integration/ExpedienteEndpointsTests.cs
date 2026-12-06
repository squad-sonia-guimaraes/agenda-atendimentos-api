using System.Net;
using System.Net.Http.Json;
using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class ExpedienteEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ExpedienteEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Expediente_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/expediente/profissional/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Expediente_CadastrarEListar_DeveRetornar201E200()
    {
        using var client = _factory.CreateClient();
        var auth = await _factory.CadastrarEAutenticarAsync(client);

        var createResponse = await client.PostAsJsonAsync("/api/expediente", new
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

        var listResponse = await client.GetAsync($"/api/expediente/profissional/{auth.ProfissionalId}");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
    }

    [Fact]
    public async Task Expediente_ComHoraInicioMaiorQueFim_DeveRetornar400()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync("/api/expediente", new
        {
            DiaSemana = DayOfWeek.Wednesday,
            HoraInicio = "18:00",
            HoraFim = "08:00"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Expediente_ConsultarDeOutraProfissional_DeveRetornar403()
    {
        using var clientA = _factory.CreateClient();
        var authA = await _factory.CadastrarEAutenticarAsync(clientA, "Profissional A");

        using var clientB = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientB, "Profissional B");

        var response = await clientB.GetAsync($"/api/expediente/profissional/{authA.ProfissionalId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
