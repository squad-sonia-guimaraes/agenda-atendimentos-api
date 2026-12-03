using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    //public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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

            builder.HasMany(p => p.Clientes)
                .WithOne(c => c.Profissional)
                .HasForeignKey(c => c.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(builder =>
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.ClienteId);

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Telefone)
                .IsRequired()
                .HasMaxLength(20);

            // Toda listagem filtra por ProfissionalId, então o índice ajuda
            builder.HasIndex(c => c.ProfissionalId)
                .HasDatabaseName("IX_Clientes_ProfissionalId");

            // Bloqueia a exclusão do cliente se houver agendamentos vinculados
            //builder.HasMany(c => c.Agendamentos)
            //    .WithOne(a => a.Cliente)
            //    .HasForeignKey(a => a.ClienteId)
            //    .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}