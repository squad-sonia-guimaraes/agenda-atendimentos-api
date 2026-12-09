using System.Net;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class SwaggerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SwaggerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/swagger/v1/swagger.json")]
    [InlineData("/index.html")]
    public async Task Swagger_ForaDeDevelopment_DeveEstarDisponivelSemToken(string rota)
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(rota);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
