using System.Net.Http.Headers;
using System.Net.Http.Json;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.DTOs.Auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AgendaAtendimentos.Tests.Infrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"AgendaAtendimentosTestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["DatabaseProvider"] = "Sqlite",
                    ["ConnectionStrings:DefaultConnection"] = "Data Source=:memory:",
                    ["Jwt:Key"] = "ChaveSecretaSuperSeguraParaTestesAutomatizados123456!",
                    ["Jwt:Issuer"] = "AgendaAtendimentos.Tests",
                    ["Jwt:Audience"] = "AgendaAtendimentos.Tests.Clientes",
                    ["Jwt:ExpiracaoMinutos"] = "60",
                    ["Cors:OrigensPermitidas:0"] = "http://localhost:5173"
                });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            // Usa uma data fixa para testar regras temporais.
            services.RemoveAll<TimeProvider>();

            services.AddSingleton<TimeProvider>(
                new TimeProviderFixo(TimeProviderFixo.AgoraPadrao));
        });
    }

    public async Task<AuthResponseDTO> CadastrarEAutenticarAsync(
        HttpClient client,
        string nome = "Profissional Teste",
        string? email = null,
        string senha = "SenhaForte@123")
    {
        var emailFinal =
            email ?? $"prof_{Guid.NewGuid():N}@teste.com";

        var response = await client.PostAsJsonAsync(
            "/api/auth/cadastro",
            new
            {
                Nome = nome,
                Email = emailFinal,
                Senha = senha
            });

        response.EnsureSuccessStatusCode();

        var auth = await response.Content
            .ReadFromJsonAsync<AuthResponseDTO>()
            ?? throw new InvalidOperationException(
                "Não foi possível desserializar AuthResponseDTO.");

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token);

        return auth;
    }

    public async Task ExecutarComDbAsync(
        Func<AppDbContext, Task> acao)
    {
        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await db.Database.EnsureCreatedAsync();

        await acao(db);
    }
}