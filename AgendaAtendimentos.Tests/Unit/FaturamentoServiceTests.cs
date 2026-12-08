using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class FaturamentoServiceTests
{
    private const int ProfissionalId = 1;

    private readonly Mock<IAgendamentoRepository> _repositoryMock = new();
    private readonly FaturamentoService _service;

    public FaturamentoServiceTests()
    {
        _service = new FaturamentoService(_repositoryMock.Object);
    }

    [Fact]
    public async Task Deve_Somar_E_Contar_Apenas_Agendamentos_Concluidos()
    {
        var agendamentos = new List<Agendamento>
        {
            Novo(StatusAgendamento.Concluido, 100.50m, new(2026, 11, 3, 10, 0, 0)),
            Novo(StatusAgendamento.Concluido, 200.00m, new(2026, 11, 10, 14, 0, 0)),
            Novo(StatusAgendamento.Faltou,    999.00m, new(2026, 11, 12, 9, 0, 0)),
            Novo(StatusAgendamento.Cancelado, 888.00m, new(2026, 11, 15, 16, 0, 0)),
            Novo(StatusAgendamento.Agendado,  777.00m, new(2026, 11, 20, 11, 0, 0))
        };

        _repositoryMock
            .Setup(r => r.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(agendamentos);

        var resultado = await _service.ConsultarFaturamentoMensalAsync(ProfissionalId, 11, 2026);

        Assert.Equal(11, resultado.Mes);
        Assert.Equal(2026, resultado.Ano);
        Assert.Equal(300.50m, resultado.ValorTotal);
        Assert.Equal(2, resultado.QuantidadeAtendimentosConcluidos);
    }

    [Fact]
    public async Task Deve_Retornar_Zero_Quando_Nao_Houver_Concluidos()
    {
        _repositoryMock
            .Setup(r => r.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Agendamento>());

        var resultado = await _service.ConsultarFaturamentoMensalAsync(ProfissionalId, 11, 2026);

        Assert.Equal(0m, resultado.ValorTotal);
        Assert.Equal(0, resultado.QuantidadeAtendimentosConcluidos);
    }

    [Fact]
    public async Task Deve_Retornar_Zero_Quando_Existirem_Apenas_Faltou_Cancelado_E_Agendado()
    {
        var agendamentos = new List<Agendamento>
        {
            Novo(StatusAgendamento.Faltou,    150m, new(2026, 11, 5, 10, 0, 0)),
            Novo(StatusAgendamento.Cancelado, 150m, new(2026, 11, 6, 10, 0, 0)),
            Novo(StatusAgendamento.Agendado,  150m, new(2026, 11, 7, 10, 0, 0))
        };

        _repositoryMock
            .Setup(r => r.ListarConcluidosPorMesAsync(ProfissionalId, 11, 2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(agendamentos);

        var resultado = await _service.ConsultarFaturamentoMensalAsync(ProfissionalId, 11, 2026);

        Assert.Equal(0m, resultado.ValorTotal);
        Assert.Equal(0, resultado.QuantidadeAtendimentosConcluidos);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public async Task Deve_Lancar_ValidacaoException_Quando_Mes_For_Invalido(int mesInvalido)
    {
        var excecao = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ConsultarFaturamentoMensalAsync(ProfissionalId, mesInvalido, 2026));

        Assert.Contains("mês", excecao.Message);
        VerificarQueRepositoryNaoFoiChamado();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1999)]
    [InlineData(3000)]
    public async Task Deve_Lancar_ValidacaoException_Quando_Ano_For_Invalido(int anoInvalido)
    {
        var excecao = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ConsultarFaturamentoMensalAsync(ProfissionalId, 11, anoInvalido));

        Assert.Contains("ano", excecao.Message);
        VerificarQueRepositoryNaoFoiChamado();
    }

    [Fact]
    public async Task Deve_Repassar_ProfissionalId_Ao_Repository()
    {
        const int outraProfissional = 42;

        _repositoryMock
            .Setup(r => r.ListarConcluidosPorMesAsync(outraProfissional, 5, 2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Agendamento>());

        await _service.ConsultarFaturamentoMensalAsync(outraProfissional, 5, 2026);

        _repositoryMock.Verify(
            r => r.ListarConcluidosPorMesAsync(outraProfissional, 5, 2026, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private void VerificarQueRepositoryNaoFoiChamado() =>
        _repositoryMock.Verify(
            r => r.ListarConcluidosPorMesAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);

    private static Agendamento Novo(StatusAgendamento status, decimal valor, DateTime inicio) => new()
    {
        ProfissionalId = ProfissionalId,
        StatusAgendamento = status,
        ValorAtendimento = valor,
        HorarioInicio = inicio,
        HorarioFim = inicio.AddHours(1)
    };
}