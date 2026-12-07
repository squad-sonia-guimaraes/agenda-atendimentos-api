using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class ExpedienteServiceTests
{
    private readonly Mock<IExpedienteRepository> _repoMock;
    private readonly Mock<IUsuariaLogadaService> _usuariaMock;
    private readonly ExpedienteService _service;

    public ExpedienteServiceTests()
    {
        _repoMock = new Mock<IExpedienteRepository>();
        _usuariaMock = new Mock<IUsuariaLogadaService>();
        _usuariaMock.Setup(u => u.ObterProfissionalId()).Returns(1);
        _service = new ExpedienteService(_repoMock.Object, _usuariaMock.Object);
    }

    [Theory]
    [InlineData("18:00", "08:00")]
    [InlineData("08:00", "08:00")]
    public async Task CriarExpediente_ComHoraInicioMaiorOuIgualAHoraFim_DeveLancarArgumentException(
        string inicio,
        string fim)
    {
        var request = new RequestCriarExpediente
        {
            DiaSemana = DayOfWeek.Monday,
            HoraInicio = inicio,
            HoraFim = fim
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarExpediente(request));
        _repoMock.Verify(r => r.CriarExpediente(It.IsAny<Expediente>()), Times.Never);
    }

    [Fact]
    public async Task CriarExpediente_QuandoDiaSemanaJaCadastrado_DeveLancarArgumentException()
    {
        _repoMock
            .Setup(r => r.ExisteExpedienteNoDia(1, DayOfWeek.Tuesday, null))
            .ReturnsAsync(true);

        var request = new RequestCriarExpediente
        {
            DiaSemana = DayOfWeek.Tuesday,
            HoraInicio = "08:00",
            HoraFim = "18:00"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CriarExpediente(request));
    }

    [Fact]
    public async Task ObterExpedientes_DeveBuscarApenasDaProfissionalLogada()
    {
        _repoMock
            .Setup(r => r.ObterPorProfissionalId(1))
            .ReturnsAsync(new List<Expediente>());

        await _service.ObterExpedientes();

        _repoMock.Verify(r => r.ObterPorProfissionalId(1), Times.Once);
    }

    [Fact]
    public async Task AtualizarExpediente_QuandoNaoEncontradoParaProfissionalLogada_DeveRetornarNull()
    {
        _repoMock
            .Setup(r => r.ObterPorId(10, 1))
            .ReturnsAsync((Expediente?)null);

        var request = new RequestAtualizarExpediente
        {
            HoraInicio = "08:00",
            HoraFim = "12:00"
        };

        var resultado = await _service.AtualizarExpediente(10, request);

        Assert.Null(resultado);
        _repoMock.Verify(r => r.AtualizarExpediente(It.IsAny<Expediente>()), Times.Never);
    }

    [Fact]
    public async Task RemoverExpediente_QuandoNaoEncontradoParaProfissionalLogada_DeveRetornarFalse()
    {
        _repoMock
            .Setup(r => r.ObterPorId(10, 1))
            .ReturnsAsync((Expediente?)null);

        var removido = await _service.RemoverExpediente(10);

        Assert.False(removido);
        _repoMock.Verify(r => r.RemoverExpediente(It.IsAny<Expediente>()), Times.Never);
    }
}