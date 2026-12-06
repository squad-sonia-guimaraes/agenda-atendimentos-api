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
    public async Task ObterPorProfissionalId_QuandoOutroProfissional_DeveLancarUnauthorizedAccessException()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.ObterPorProfissionalId(profissionalId: 99));
    }
}
