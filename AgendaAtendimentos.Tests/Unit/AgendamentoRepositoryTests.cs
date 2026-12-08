using AgendaAtendimentos.Data;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Tests.Unit;

public class AgendamentoRepositoryTests : IDisposable
{
    private const int ProfissionalId = 1;
    private const int OutraProfissionalId = 2;

    private readonly AppDbContext _db;
    private readonly AgendamentoRepository _repo;

    public AgendamentoRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"AgendamentoRepositoryDb_{Guid.NewGuid()}")
            .Options;

        _db = new AppDbContext(options);
        _repo = new AgendamentoRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task ListarConcluidosPorMes_DeveRetornarApenasAgendamentosConcluidos()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 5, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Faltou, new(2026, 11, 10, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Cancelado, new(2026, 11, 11, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Agendado, new(2026, 11, 12, 10, 0, 0)));

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Single(resultado);
        Assert.All(resultado, a => Assert.Equal(StatusAgendamento.Concluido, a.StatusAgendamento));
    }

    [Fact]
    public async Task ListarConcluidosPorMes_DeveRetornarApenasDaProfissionalInformada()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 5, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 6, 10, 0, 0)),
            Novo(OutraProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 15, 10, 0, 0)));

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, a => Assert.Equal(ProfissionalId, a.ProfissionalId));
    }

    [Fact]
    public async Task ListarConcluidosPorMes_DeveIncluirPrimeiroEUltimoMomentoDoMes()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 1, 0, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 30, 23, 59, 0)));

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public async Task ListarConcluidosPorMes_DeveIgnorarOutrosMesesEOutrosAnos()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 10, 31, 23, 59, 0)), // mês anterior
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 12, 1, 0, 0, 0)),    // mês seguinte
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2025, 11, 15, 10, 0, 0))); // mesmo mês, outro ano

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ListarConcluidosPorMes_SemAgendamentosConcluidos_DeveRetornarListaVazia()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Faltou, new(2026, 11, 10, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Cancelado, new(2026, 11, 11, 10, 0, 0)));

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ListarConcluidosPorMes_DeveRetornarOrdenadoPorHorarioInicio()
    {
        await SalvarAsync(
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 20, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 3, 10, 0, 0)),
            Novo(ProfissionalId, StatusAgendamento.Concluido, new(2026, 11, 12, 10, 0, 0)));

        var resultado = await _repo.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026);

        Assert.Equal(
            resultado.OrderBy(a => a.HorarioInicio).ToList(),
            resultado.ToList());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public async Task ListarConcluidosPorMes_ComMesInvalido_DeveLancarArgumentOutOfRangeException(int mes)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _repo.ListarConcluidosPorMesAsync(ProfissionalId, mes, 2026));
    }

    private async Task SalvarAsync(params Agendamento[] agendamentos)
    {
        await _db.Agendamentos.AddRangeAsync(agendamentos);
        await _db.SaveChangesAsync();
    }

    private static Agendamento Novo(
        int profissionalId,
        StatusAgendamento status,
        DateTime inicio) => new()
    {
        ProfissionalId = profissionalId,
        StatusAgendamento = status,
        HorarioInicio = inicio,
        HorarioFim = inicio.AddHours(1),
        ValorAtendimento = 100m
    };
}