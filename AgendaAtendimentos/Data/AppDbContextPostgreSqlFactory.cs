using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgendaAtendimentos.Data;

public class AppDbContextPostgreSqlFactory
    : IDesignTimeDbContextFactory<AppDbContextPostgreSql>
{
    public AppDbContextPostgreSql CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContextPostgreSql>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=agenda_migrations;Username=postgres;Password=placeholder")
            .Options;

        return new AppDbContextPostgreSql(options);
    }
}