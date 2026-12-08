using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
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
            _repositoryMock.Object);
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