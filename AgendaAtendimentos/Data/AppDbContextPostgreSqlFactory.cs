using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgendaAtendimentos.Data;

public class AppDbContextPostgreSqlFactory
    : IDesignTimeDbContextFactory<AppDbContextPostgreSql>
{
    public AppDbContextPostgreSql CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "A connection string PostgreSQL não foi configurada.");
        }

        var options = new DbContextOptionsBuilder<AppDbContextPostgreSql>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContextPostgreSql(options);
    }
}