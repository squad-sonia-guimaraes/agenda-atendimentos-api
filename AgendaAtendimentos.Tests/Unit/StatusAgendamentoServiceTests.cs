using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Tests.Infrastructure;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class StatusAgendamentoServiceTests
{
    private readonly Mock<IAgendamentoRepository> _repositoryMock;
    private readonly StatusAgendamentoService _service;

    public StatusAgendamentoServiceTests()
    {
        _repositoryMock = new Mock<IAgendamentoRepository>();

        _service = new StatusAgendamentoService(
            _repositoryMock.Object,
            new TimeProviderFixo(TimeProviderFixo.AgoraPadrao));
    }

    private void ConfigurarAgendamento(DateTime horarioInicio)
    {
        _repositoryMock
            .Setup(r => r.BuscarPorIdAsync(1, 1))
            .ReturnsAsync(new Agendamento
            {
                AgendamentoId = 1,
                ProfissionalId = 1,
                HorarioInicio = horarioInicio,
                HorarioFim = horarioInicio.AddMinutes(45),
                StatusAgendamento = StatusAgendamento.Agendado
            });
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Faltou)]
    public async Task AtualizarStatusAsync_ConcluidoOuFaltouAntesDoHorario_DeveLancarExcecao(
        StatusAgendamento novoStatus)
    {
        ConfigurarAgendamento(TimeProviderFixo.AgoraPadrao.AddHours(1));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AtualizarStatusAsync(
                1,
                new AtualizarStatusAgendamentoRequest { StatusAgendamento = novoStatus },
                1));

        _repositoryMock.Verify(r => r.SalvarAlteracoesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Faltou)]
    public async Task AtualizarStatusAsync_ConcluidoOuFaltouDepoisDoInicio_DevePermitir(
        StatusAgendamento novoStatus)
    {
        ConfigurarAgendamento(TimeProviderFixo.AgoraPadrao);

        var resposta = await _service.AtualizarStatusAsync(
            1,
            new AtualizarStatusAgendamentoRequest { StatusAgendamento = novoStatus },
            1);

        Assert.Equal(novoStatus, resposta.StatusAgendamento);
    }

    [Fact]
    public async Task AtualizarStatusAsync_CancelarAgendamentoFuturo_DevePermitir()
    {
        ConfigurarAgendamento(TimeProviderFixo.AgoraPadrao.AddDays(7));

        var resposta = await _service.AtualizarStatusAsync(
            1,
            new AtualizarStatusAgendamentoRequest { StatusAgendamento = StatusAgendamento.Cancelado },
            1);

        Assert.Equal(StatusAgendamento.Cancelado, resposta.StatusAgendamento);
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Cancelado)]
    [InlineData(StatusAgendamento.Faltou)]
    public void ValidarTransicaoStatus_DeAgendadoParaStatusFinal_DevePermitir(
        StatusAgendamento novoStatus)
    {
        var excecao = Record.Exception(() =>
            _service.ValidarTransicaoStatus(
                StatusAgendamento.Agendado,
                novoStatus));

        Assert.Null(excecao);
    }

    [Theory]
    [InlineData(StatusAgendamento.Agendado, StatusAgendamento.Agendado)]
    [InlineData(StatusAgendamento.Concluido, StatusAgendamento.Agendado)]
    [InlineData(StatusAgendamento.Concluido, StatusAgendamento.Cancelado)]
    [InlineData(StatusAgendamento.Cancelado, StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Cancelado, StatusAgendamento.Agendado)]
    [InlineData(StatusAgendamento.Faltou, StatusAgendamento.Agendado)]
    [InlineData(StatusAgendamento.Faltou, StatusAgendamento.Concluido)]
    public void ValidarTransicaoStatus_ComTransicaoProibida_DeveLancarExcecao(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus)
    {
        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidarTransicaoStatus(
                statusAtual,
                novoStatus));
    }

    [Theory]
    [InlineData(StatusAgendamento.Concluido)]
    [InlineData(StatusAgendamento.Cancelado)]
    [InlineData(StatusAgendamento.Faltou)]
    public void ValidarTransicaoStatus_ComStatusFinalizado_DeveBloquear(
        StatusAgendamento statusAtual)
    {
        Assert.Throws<InvalidOperationException>(() =>
            _service.ValidarTransicaoStatus(
                statusAtual,
                StatusAgendamento.Agendado));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    [InlineData(-1)]
    public void ValidarTransicaoStatus_ComStatusAtualInvalido_DeveRejeitar(
        int valor)
    {
        Assert.Throws<ArgumentException>(() =>
            _service.ValidarTransicaoStatus(
                (StatusAgendamento)valor,
                StatusAgendamento.Concluido));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    [InlineData(-1)]
    public void ValidarTransicaoStatus_ComNovoStatusInvalido_DeveRejeitar(
        int valor)
    {
        Assert.Throws<ArgumentException>(() =>
            _service.ValidarTransicaoStatus(
                StatusAgendamento.Agendado,
                (StatusAgendamento)valor));
    }

    [Fact]
    public void StatusAgendamento_DevePossuirValoresDefinidos()
    {
        Assert.Equal(1, (int)StatusAgendamento.Agendado);
        Assert.Equal(2, (int)StatusAgendamento.Concluido);
        Assert.Equal(3, (int)StatusAgendamento.Cancelado);
        Assert.Equal(4, (int)StatusAgendamento.Faltou);
    }
}