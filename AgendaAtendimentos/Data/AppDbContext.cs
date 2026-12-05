using AgendaAtendimentos.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Expediente> Expedientes => Set<Expediente>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Servico> Servicos => Set<Servico>();

    // TODO: Integrar após entidade Agendamento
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

            // Relacionamento entre Cliente e Profissional
            builder.HasOne(c => c.Profissional)
                .WithMany(p => p.Clientes)
                .HasForeignKey(c => c.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Servico>(builder =>
        {
            builder.ToTable("Servicos");

            builder.HasKey(s => s.ServicoId);

            builder.Property(s => s.NomeServico)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.DuracaoMinutos)
                .IsRequired();

            builder.Property(s => s.Preco)
                .IsRequired();

            builder.HasIndex(s => s.ProfissionalId)
                .HasDatabaseName("IX_Servicos_ProfissionalId");

            builder.HasOne(s => s.Profissional)
                .WithMany()
                .HasForeignKey(s => s.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

            // TODO: Configurar relacionamento com Agendamento
        });

        modelBuilder.Entity<Expediente>()
        .HasOne<Profissional>()
        .WithMany()
        .HasForeignKey(e => e.ProfissionalId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}