namespace AgendaAtendimentos.Tests.Infrastructure;

// Ignora o teste quando não há PostgreSQL configurado (ex.: dotnet test local).
// No CI, a connection string é definida no passo do teste PostgreSQL.
public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Skip = "Defina ConnectionStrings__DefaultConnection com um PostgreSQL para rodar este teste.";
        }
    }
}