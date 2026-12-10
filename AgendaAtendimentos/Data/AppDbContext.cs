using AgendaAtendimentos.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected AppDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Expediente> Expedientes => Set<Expediente>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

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

            // Exclusão lógica para preservar o histórico.
            builder.Property(c => c.Ativo)
                .IsRequired()
                .HasDefaultValue(true);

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

            // Exclusão lógica para preservar o histórico.
            builder.Property(s => s.Ativo)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasIndex(s => s.ProfissionalId)
                .HasDatabaseName("IX_Servicos_ProfissionalId");

            builder.HasOne(s => s.Profissional)
                .WithMany()
                .HasForeignKey(s => s.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

        });

        modelBuilder.Entity<Expediente>(builder =>
        {
            builder.ToTable("Expedientes");

            builder.HasKey(e => e.Id);

            builder.HasOne<Profissional>()
                .WithMany()
                .HasForeignKey(e => e.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Agendamento>(builder =>
        {
            builder.ToTable("Agendamentos");

            builder.HasKey(a => a.AgendamentoId);

            builder.Property(a => a.HorarioInicio)
                .IsRequired();

            builder.Property(a => a.HorarioFim)
                .IsRequired();

            builder.Property(a => a.ValorAtendimento)
                .IsRequired();

            builder.Property(a => a.StatusAgendamento)
                .IsRequired();

            // Com profissional
            builder.HasOne(a => a.Profissional)
                .WithMany()
                .HasForeignKey(a => a.ProfissionalId)
                .OnDelete(DeleteBehavior.Restrict);

            // Com cliente
            builder.HasOne(a => a.Cliente)
                .WithMany(c => c.Agendamentos)
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Com serviço
            builder.HasOne(a => a.Servico)
                .WithMany(s => s.Agendamentos)
                .HasForeignKey(a => a.ServicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new
            {
                a.ProfissionalId,
                a.HorarioInicio
            })
            .HasDatabaseName("IX_Agendamentos_ProfissionalId_HorarioInicio");
        });
    }
}