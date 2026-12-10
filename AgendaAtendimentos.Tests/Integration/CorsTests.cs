using System.Net;
using AgendaAtendimentos.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;

namespace AgendaAtendimentos.Tests.Integration;

public class CorsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Rota = "/api/clientes";
    private const string OrigemPermitida = "http://localhost:5173";

    private readonly CustomWebApplicationFactory _factory;

    public CorsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private static HttpRequestMessage CriarPreflight(string origem)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, Rota);
        request.Headers.Add("Origin", origem);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");
        return request;
    }

    [Fact]
    public async Task Preflight_DeOrigemPermitida_DeveLiberarSemToken()
    {
        using var client = _factory.CreateClient();

        var response = await client.SendAsync(CriarPreflight(OrigemPermitida));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(
            OrigemPermitida,
            Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Preflight_ComRedirecionamentoHttpsAtivo_DeveLiberarSemRedirecionar()
    {
        using var client = _factory
            .WithWebHostBuilder(builder => builder.UseSetting("https_port", "7036"))
            .CreateClient(new() { AllowAutoRedirect = false });

        var response = await client.SendAsync(CriarPreflight(OrigemPermitida));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(
            OrigemPermitida,
            Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Preflight_DeOrigemNaoPermitida_NaoDeveLiberar()
    {
        using var client = _factory.CreateClient();

        var response = await client.SendAsync(CriarPreflight("http://site-desconhecido.com"));

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Requisicao_DeOrigemPermitida_DeveRetornarCabecalhoCors()
    {
        using var client = _factory.CreateClient();
        await _factory.CadastrarEAutenticarAsync(client);

        var request = new HttpRequestMessage(HttpMethod.Get, Rota);
        request.Headers.Add("Origin", OrigemPermitida);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            OrigemPermitida,
            Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }
}
