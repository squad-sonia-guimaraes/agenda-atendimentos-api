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
}

    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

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

        base.OnModelCreating(modelBuilder);
    }
