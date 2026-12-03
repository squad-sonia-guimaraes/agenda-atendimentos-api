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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Garante que o e-mail da profissional seja único.
        modelBuilder.Entity<Profissional>()
            .HasIndex(profissional => profissional.Email)
            .IsUnique();

        // Configura o relacionamento entre Profissional e Cliente.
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

            // Relacionamento entre Cliente e Profissional.
            builder.HasOne(c => c.Profissional)
                .WithMany(p => p.Clientes)
                .HasForeignKey(c => c.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

            // TODO: Integrar relacionamento com Agendamento após a Dev 5.
        });
    }
}