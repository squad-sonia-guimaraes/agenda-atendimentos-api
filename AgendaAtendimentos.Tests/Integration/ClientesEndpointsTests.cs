using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class ClientesEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ClientesEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Clientes_SemToken_DeveRetornar401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/clientes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Clientes_CadastrarListarEBuscar_DeveRetornar201E200ComIsolamento()
    {
        using var clientA = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientA, "Profissional A");

        using var clientB = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(clientB, "Profissional B");

        var createResponse = await clientA.PostAsJsonAsync("/api/clientes", new
        {
            NomeCliente = "Juliana Costa",
            Telefone = "(11) 98888-7777"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var cliente = await createResponse.Content.ReadFromJsonAsync<ClienteResponse>();
        Assert.NotNull(cliente);
        Assert.True(cliente!.ClienteId > 0);
        Assert.Equal("Juliana Costa", cliente.NomeCliente);
        Assert.Equal("(11) 98888-7777", cliente.Telefone);

        var getProprio = await clientA.GetAsync($"/api/clientes/{cliente.ClienteId}");
        Assert.Equal(HttpStatusCode.OK, getProprio.StatusCode);

        var getOutro = await clientB.GetAsync($"/api/clientes/{cliente.ClienteId}");
        Assert.Equal(HttpStatusCode.NotFound, getOutro.StatusCode);
    }

    [Fact]
    public async Task Clientes_CadastrarComPayloadInvalido_DeveRetornar400()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var response = await client.PostAsJsonAsync("/api/clientes", new
        {
            NomeCliente = "A",
            Telefone = ""
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = json.GetProperty("errors");
        Assert.True(errors.TryGetProperty("NomeCliente", out _));
        Assert.True(errors.TryGetProperty("Telefone", out _));
    }
}
