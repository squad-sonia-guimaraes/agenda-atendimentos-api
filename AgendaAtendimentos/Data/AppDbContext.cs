using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Profissional> Profissionais => Set<Profissional>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Profissional>()
            .HasIndex(profissional => profissional.Email)
            .IsUnique();
    }
}