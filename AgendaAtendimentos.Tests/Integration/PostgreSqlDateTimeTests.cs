using AgendaAtendimentos.Data;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Tests.Infrastructure;

namespace AgendaAtendimentos.Tests.Integration;

public class PostgreSqlDateTimeTests
{
    [PostgreSqlFact]
    [Trait("Category", "PostgreSql")]
    public async Task Agendamento_ComHorarioLocal_DevePersistirSemAlterarFuso()
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        Assert.False(string.IsNullOrWhiteSpace(connectionString));

        var options = new DbContextOptionsBuilder<AppDbContextPostgreSql>()
            .UseNpgsql(connectionString)
            .Options;

        var horarioInicio = new DateTime(
            2026, 12, 10, 10, 0, 0,
            DateTimeKind.Unspecified);

        var horarioFim = new DateTime(
            2026, 12, 10, 10, 45, 0,
            DateTimeKind.Unspecified);

        int agendamentoId;
        int profissionalId;

        await using (var db = new AppDbContextPostgreSql(options))
        {
            var profissional = new Profissional
            {
                Nome = "Profissional Teste",
                Email = $"postgres-{Guid.NewGuid():N}@teste.local",
                SenhaHash = "hash-teste"
            };

            db.Profissionais.Add(profissional);
            await db.SaveChangesAsync();

            profissionalId = profissional.ProfissionalId;

            var cliente = new Cliente
            {
                ProfissionalId = profissionalId,
                NomeCliente = "Cliente Teste",
                Telefone = "11999990000"
            };

            var servico = new Servico
            {
                ProfissionalId = profissionalId,
                NomeServico = "Manicure",
                DuracaoMinutos = 45,
                Preco = 80m
            };

            db.Clientes.Add(cliente);
            db.Servicos.Add(servico);

            await db.SaveChangesAsync();

            var agendamento = new Agendamento
            {
                ProfissionalId = profissionalId,
                ClienteId = cliente.ClienteId,
                ServicoId = servico.ServicoId,
                HorarioInicio = horarioInicio,
                HorarioFim = horarioFim,
                ValorAtendimento = 80m,
                StatusAgendamento = StatusAgendamento.Agendado
            };

            db.Agendamentos.Add(agendamento);
            await db.SaveChangesAsync();

            agendamentoId = agendamento.AgendamentoId;
        }

        await using (var db = new AppDbContextPostgreSql(options))
        {
            var agendamento = await db.Agendamentos
                .AsNoTracking()
                .SingleAsync(a => a.AgendamentoId == agendamentoId);

            Assert.Equal(horarioInicio, agendamento.HorarioInicio);
            Assert.Equal(horarioFim, agendamento.HorarioFim);

            Assert.Equal(
                DateTimeKind.Unspecified,
                agendamento.HorarioInicio.Kind);

            Assert.Equal(
                DateTimeKind.Unspecified,
                agendamento.HorarioFim.Kind);
        }
    }
}