using AgendaAtendimentos.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Data;

public class AppDbContextPostgreSql : AppDbContext
{
    public AppDbContextPostgreSql(
        DbContextOptions<AppDbContextPostgreSql> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Horários locais sem fuso.
        modelBuilder.Entity<Agendamento>()
            .Property(a => a.HorarioInicio)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Agendamento>()
            .Property(a => a.HorarioFim)
            .HasColumnType("timestamp without time zone");

        // Valores monetários com duas casas decimais.
        modelBuilder.Entity<Agendamento>()
            .Property(a => a.ValorAtendimento)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Servico>()
            .Property(s => s.Preco)
            .HasPrecision(18, 2);
    }
}