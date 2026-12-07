using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Cadastro_ComDadosValidos_DeveRetornar201EFormatoEsperado()
    {
        using var client = _factory.CreateClient();
        var email = $"maria_{Guid.NewGuid():N}@teste.com";

        var response = await client.PostAsJsonAsync("/api/auth/cadastro", new
        {
            Nome = "Maria Silva",
            Email = email,
            Senha = "SenhaForte@123"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
        Assert.NotNull(body);
        Assert.True(body!.ProfissionalId > 0);
        Assert.Equal("Maria Silva", body.Nome);
        Assert.Equal(email.ToLowerInvariant(), body.Email);
        Assert.False(string.IsNullOrWhiteSpace(body.Token));
        Assert.True(body.ExpiraEm > DateTime.UtcNow);
    }

    [Fact]
    public async Task Cadastro_ComDadosInvalidos_DeveRetornar400ApontandoCampos()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/cadastro", new
        {
            Nome = "",
            Email = "email-invalido",
            Senha = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = json.GetProperty("errors");
        Assert.True(errors.TryGetProperty("Nome", out _));
        Assert.True(errors.TryGetProperty("Email", out _));
        Assert.True(errors.TryGetProperty("Senha", out _));
    }

    [Fact]
    public async Task Cadastro_ComEmailDuplicado_DeveRetornar400()
    {
        using var client = _factory.CreateClient();
        var email = $"duplicado_{Guid.NewGuid():N}@teste.com";

        var primeiro = await client.PostAsJsonAsync("/api/auth/cadastro", new
        {
            Nome = "Ana",
            Email = email,
            Senha = "SenhaForte@123"
        });
        Assert.Equal(HttpStatusCode.Created, primeiro.StatusCode);

        var segundo = await client.PostAsJsonAsync("/api/auth/cadastro", new
        {
            Nome = "Ana Outra",
            Email = email,
            Senha = "SenhaForte@123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, segundo.StatusCode);
    }

    [Fact]
    public async Task Login_ComCredenciaisValidasEInvalidas_DeveRetornar200E401()
    {
        using var client = _factory.CreateClient();
        var email = $"login_{Guid.NewGuid():N}@teste.com";
        const string senha = "SenhaForte@123";

        await _factory.CadastrarEAutenticarAsync(client, "Carla", email, senha);
        client.DefaultRequestHeaders.Authorization = null;

        var loginOk = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Senha = senha
        });
        Assert.Equal(HttpStatusCode.OK, loginOk.StatusCode);

        var auth = await loginOk.Content.ReadFromJsonAsync<AuthResponseDTO>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.Token));

        var loginInvalido = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Senha = "SenhaErrada@999"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, loginInvalido.StatusCode);
    }
}
