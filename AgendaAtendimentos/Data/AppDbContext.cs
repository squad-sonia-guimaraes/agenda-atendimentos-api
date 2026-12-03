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
        modelBuilder.Entity<Cliente>()
            .HasOne<Profissional>()
            .WithMany()
            .HasForeignKey(cliente => cliente.ProfissionalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}