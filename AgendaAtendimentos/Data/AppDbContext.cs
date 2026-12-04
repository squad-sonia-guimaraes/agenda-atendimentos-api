using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    // TODO: Integrar após disponibilização da entidade Agendamento.
    // public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    // TODO: Integrar Agendamento quando a entidade estiver disponível.
    // public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Profissional>(builder =>
        {
            builder.ToTable("Profissionais");

            builder.HasKey(p => p.ProfissionalId);

            builder.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(254);

            builder.Property(p => p.SenhaHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(p => p.Email)
                .IsUnique()
                .HasDatabaseName("IX_Profissionais_Email");
        });

        modelBuilder.Entity<Cliente>(builder =>
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.ClienteId);

            builder.Property(c => c.NomeCliente)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Telefone)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasIndex(c => c.ProfissionalId)
                .HasDatabaseName("IX_Clientes_ProfissionalId");

            builder.HasOne(c => c.Profissional)
                .WithMany(p => p.Clientes)
                .HasForeignKey(c => c.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

            // TODO: Integrar relacionamento com Agendamento após a Dev 5.
            // TODO: Configurar relacionamento com Agendamento
        });
    }
}