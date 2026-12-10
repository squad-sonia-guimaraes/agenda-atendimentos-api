using AgendaAtendimentos.Data;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Tests.Unit;

public class AgendamentoRegrasTests
{
    private static AppDbContext CriarDbContextEmMemoria()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"AgendamentoRegrasDb_{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }

    [Theory]
    [InlineData(10, 0, 11, 0, true)]   // Mesmo intervalo exato
    [InlineData(9, 30, 10, 30, true)]  // Sobrepõe início
    [InlineData(10, 30, 11, 30, true)] // Sobrepõe fim
    [InlineData(10, 15, 10, 45, true)] // Contido no intervalo existente
    [InlineData(9, 0, 12, 0, true)]    // Engloba o intervalo existente
    [InlineData(9, 0, 10, 0, false)]   // Encerra exatamente quando o outro começa (sem conflito)
    [InlineData(11, 0, 12, 0, false)]  // Inicia exatamente quando o outro termina (sem conflito)
    public async Task VerificarConflitoAsync_DeveDetectarSobreposicaoCorretamente(
        int horaInicio, int minInicio,
        int horaFim, int minFim,
        bool esperaConflito)
    {
        await using var db = CriarDbContextEmMemoria();
        var repo = new AgendamentoRepository(db);

        var dataBase = new DateTime(2026, 12, 10);
        db.Agendamentos.Add(new Agendamento
        {
            ProfissionalId = 1,
            ClienteId = 1,
            ServicoId = 1,
            HorarioInicio = dataBase.AddHours(10),
            HorarioFim = dataBase.AddHours(11),
            ValorAtendimento = 100m,
            StatusAgendamento = StatusAgendamento.Agendado
        });
        await db.SaveChangesAsync();

        var novoInicio = dataBase.AddHours(horaInicio).AddMinutes(minInicio);
        var novoFim = dataBase.AddHours(horaFim).AddMinutes(minFim);

        var conflito = await repo.VerificarConflitoAsync(novoInicio, novoFim, profissionalId: 1);

        Assert.Equal(esperaConflito, conflito);
    }

    [Fact]
    public async Task VerificarConflitoAsync_QuandoAgendamentoExistenteCancelado_NaoDeveGerarConflito()
    {
        await using var db = CriarDbContextEmMemoria();
        var repo = new AgendamentoRepository(db);

        var dataBase = new DateTime(2026, 12, 10);
        db.Agendamentos.Add(new Agendamento
        {
            ProfissionalId = 1,
            ClienteId = 1,
            ServicoId = 1,
            HorarioInicio = dataBase.AddHours(14),
            HorarioFim = dataBase.AddHours(15),
            ValorAtendimento = 100m,
            StatusAgendamento = StatusAgendamento.Cancelado
        });
        await db.SaveChangesAsync();

        var conflito = await repo.VerificarConflitoAsync(
            dataBase.AddHours(14),
            dataBase.AddHours(15),
            profissionalId: 1);

        Assert.False(conflito);
    }

    [Fact]
    public async Task VerificarConflitoAsync_QuandoAgendamentoDeOutroProfissional_NaoDeveGerarConflito()
    {
        await using var db = CriarDbContextEmMemoria();
        var repo = new AgendamentoRepository(db);

        var dataBase = new DateTime(2026, 12, 10);
        db.Agendamentos.Add(new Agendamento
        {
            ProfissionalId = 2,
            ClienteId = 1,
            ServicoId = 1,
            HorarioInicio = dataBase.AddHours(14),
            HorarioFim = dataBase.AddHours(15),
            ValorAtendimento = 100m,
            StatusAgendamento = StatusAgendamento.Agendado
        });
        await db.SaveChangesAsync();

        var conflito = await repo.VerificarConflitoAsync(
            dataBase.AddHours(14),
            dataBase.AddHours(15),
            profissionalId: 1);

        Assert.False(conflito);
    }

    [Fact]
    public async Task ServicoPossuiAgendamentosPendentesAsync_DeveIsolarPorServicoEProfissional()
    {
        await using var db = CriarDbContextEmMemoria();
        var repo = new AgendamentoRepository(db);

        var dataBase = new DateTime(2026, 12, 10);
        db.Agendamentos.Add(new Agendamento
        {
            ProfissionalId = 1,
            ClienteId = 1,
            ServicoId = 10,
            HorarioInicio = dataBase.AddHours(9),
            HorarioFim = dataBase.AddHours(10),
            ValorAtendimento = 80m,
            StatusAgendamento = StatusAgendamento.Agendado
        });
        await db.SaveChangesAsync();

        Assert.True(await repo.ServicoPossuiAgendamentosPendentesAsync(servicoId: 10, profissionalId: 1));
        Assert.False(await repo.ServicoPossuiAgendamentosPendentesAsync(servicoId: 10, profissionalId: 2));
        Assert.False(await repo.ServicoPossuiAgendamentosPendentesAsync(servicoId: 99, profissionalId: 1));
    }

    [Theory]
    [InlineData(StatusAgendamento.Agendado, true)]
    [InlineData(StatusAgendamento.Concluido, false)]
    [InlineData(StatusAgendamento.Cancelado, false)]
    [InlineData(StatusAgendamento.Faltou, false)]
    public async Task PossuiAgendamentosPendentesAsync_SoDeveConsiderarStatusAgendado(
        StatusAgendamento status,
        bool esperado)
    {
        await using var db = CriarDbContextEmMemoria();
        var repo = new AgendamentoRepository(db);

        var dataBase = new DateTime(2026, 12, 10);
        db.Agendamentos.Add(new Agendamento
        {
            ProfissionalId = 1,
            ClienteId = 5,
            ServicoId = 10,
            HorarioInicio = dataBase.AddHours(9),
            HorarioFim = dataBase.AddHours(10),
            ValorAtendimento = 80m,
            StatusAgendamento = status
        });
        await db.SaveChangesAsync();

        Assert.Equal(esperado, await repo.ClientePossuiAgendamentosPendentesAsync(clienteId: 5, profissionalId: 1));
        Assert.Equal(esperado, await repo.ServicoPossuiAgendamentosPendentesAsync(servicoId: 10, profissionalId: 1));
    }

    [Theory]
    [InlineData("2026-12-10T09:00:00", 5, "2026-12-10T09:05:00")]
    [InlineData("2026-12-10T09:30:00", 45, "2026-12-10T10:15:00")]
    [InlineData("2026-12-10T13:15:00", 90, "2026-12-10T14:45:00")]
    [InlineData("2026-12-10T23:30:00", 60, "2026-12-11T00:30:00")]
    public void CalculoHorarioFim_DeveSomarDuracaoDoServicoAoHorarioInicio(
        string inicioIso,
        int duracaoMinutos,
        string fimEsperadoIso)
    {
        var servico = new Servico
        {
            ServicoId = 1,
            NomeServico = "Atendimento",
            DuracaoMinutos = duracaoMinutos,
            Preco = 100m
        };

        var horarioInicio = DateTime.Parse(inicioIso);
        var horarioFimCalculado = horarioInicio.AddMinutes(servico.DuracaoMinutos);

        Assert.Equal(DateTime.Parse(fimEsperadoIso), horarioFimCalculado);
    }

    [Fact]
    public async Task RegrasDeFaturamento_DeveSomarApenasConcluidosDoProfissionalNoPeriodo()
    {
        await using var db = CriarDbContextEmMemoria();

        var periodoInicio = new DateTime(2026, 12, 1);
        var periodoFim = new DateTime(2026, 12, 31, 23, 59, 59);

        db.Agendamentos.AddRange(
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 1,
                ServicoId = 1,
                HorarioInicio = new DateTime(2026, 12, 5, 10, 0, 0),
                HorarioFim = new DateTime(2026, 12, 5, 11, 0, 0),
                ValorAtendimento = 120.50m,
                StatusAgendamento = StatusAgendamento.Concluido
            },
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 2,
                ServicoId = 2,
                HorarioInicio = new DateTime(2026, 12, 10, 14, 0, 0),
                HorarioFim = new DateTime(2026, 12, 10, 14, 30, 0),
                ValorAtendimento = 79.50m,
                StatusAgendamento = StatusAgendamento.Concluido
            },
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 3,
                ServicoId = 1,
                HorarioInicio = new DateTime(2026, 12, 11, 9, 0, 0),
                HorarioFim = new DateTime(2026, 12, 11, 10, 0, 0),
                ValorAtendimento = 120.50m,
                StatusAgendamento = StatusAgendamento.Agendado
            },
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 4,
                ServicoId = 1,
                HorarioInicio = new DateTime(2026, 12, 12, 9, 0, 0),
                HorarioFim = new DateTime(2026, 12, 12, 10, 0, 0),
                ValorAtendimento = 120.50m,
                StatusAgendamento = StatusAgendamento.Cancelado
            },
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 5,
                ServicoId = 1,
                HorarioInicio = new DateTime(2026, 12, 13, 9, 0, 0),
                HorarioFim = new DateTime(2026, 12, 13, 10, 0, 0),
                ValorAtendimento = 120.50m,
                StatusAgendamento = StatusAgendamento.Faltou
            },
            new Agendamento
            {
                ProfissionalId = 2,
                ClienteId = 6,
                ServicoId = 3,
                HorarioInicio = new DateTime(2026, 12, 15, 10, 0, 0),
                HorarioFim = new DateTime(2026, 12, 15, 11, 0, 0),
                ValorAtendimento = 500.00m,
                StatusAgendamento = StatusAgendamento.Concluido
            },
            new Agendamento
            {
                ProfissionalId = 1,
                ClienteId = 1,
                ServicoId = 1,
                HorarioInicio = new DateTime(2026, 11, 28, 10, 0, 0),
                HorarioFim = new DateTime(2026, 11, 28, 11, 0, 0),
                ValorAtendimento = 300.00m,
                StatusAgendamento = StatusAgendamento.Concluido
            });
        await db.SaveChangesAsync();

        var atendimentosFaturaveis = await db.Agendamentos
            .Where(a =>
                a.ProfissionalId == 1 &&
                a.StatusAgendamento == StatusAgendamento.Concluido &&
                a.HorarioInicio >= periodoInicio &&
                a.HorarioInicio <= periodoFim)
            .ToListAsync();

        var totalFaturado = atendimentosFaturaveis.Sum(a => a.ValorAtendimento);

        Assert.Equal(2, atendimentosFaturaveis.Count);
        Assert.Equal(200.00m, totalFaturado);
    }
}
