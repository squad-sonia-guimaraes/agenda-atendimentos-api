using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Interfaces;
using AgendaAtendimentos.Tests.Infrastructure;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class ExpedienteServiceTests
{
    private readonly Mock<IExpedienteRepository> _repoMock;
    private readonly Mock<IUsuariaLogadaService> _usuariaMock;
    private readonly Mock<IAgendamentoRepository> _agendamentoRepoMock;
    private readonly ExpedienteService _service;

    // Terça-feira 03/11/2026, depois do relógio fixo dos testes (01/11/2026 08:00)
    private static readonly DateTime TercaFutura = new(2026, 11, 3);

    public ExpedienteServiceTests()
    {
        _repoMock = new Mock<IExpedienteRepository>();
        _usuariaMock = new Mock<IUsuariaLogadaService>();
        _usuariaMock.Setup(u => u.ObterProfissionalId()).Returns(1);
        _agendamentoRepoMock = new Mock<IAgendamentoRepository>();
        _agendamentoRepoMock
            .Setup(r => r.ListarPendentesAPartirDeAsync(It.IsAny<DateTime>(), 1))
            .ReturnsAsync(new List<Agendamento>());
        _service = new ExpedienteService(
            _repoMock.Object,
            _usuariaMock.Object,
            _agendamentoRepoMock.Object,
            new TimeProviderFixo(TimeProviderFixo.AgoraPadrao));
    }

    private void ConfigurarExpedienteDeTerca()
    {
        _repoMock
            .Setup(r => r.ObterPorId(10, 1))
            .ReturnsAsync(new Expediente
            {
                Id = 10,
                ProfissionalId = 1,
                DiaSemana = DayOfWeek.Tuesday,
                HoraInicio = new TimeOnly(9, 0),
                HoraFim = new TimeOnly(12, 0)
            });
        _repoMock
            .Setup(r => r.AtualizarExpediente(It.IsAny<Expediente>()))
            .ReturnsAsync((Expediente e) => e);
    }

    private void ConfigurarAgendamentoFuturo(int hora)
    {
        _agendamentoRepoMock
            .Setup(r => r.ListarPendentesAPartirDeAsync(TimeProviderFixo.AgoraPadrao, 1))
            .ReturnsAsync(new List<Agendamento>
            {
                new()
                {
                    HorarioInicio = TercaFutura.AddHours(hora),
                    HorarioFim = TercaFutura.AddHours(hora).AddMinutes(45)
                }
            });
    }

    // Expediente de terça 09:00-12:00 com um agendamento de 45 min na hora informada
    [Theory]
    [InlineData(9, "10:00", "12:00")]  // agendamento 09:00 fica antes do novo início
    [InlineData(11, "09:00", "11:30")] // agendamento 11:00-11:45 passa do novo fim
    public async Task AtualizarExpediente_DeixandoAgendamentoFuturoForaDoHorario_DeveLancarInvalidOperation(
        int horaAgendamento,
        string inicio,
        string fim)
    {
        ConfigurarExpedienteDeTerca();
        ConfigurarAgendamentoFuturo(horaAgendamento);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.AtualizarExpediente(10, new RequestAtualizarExpediente
            {
                HoraInicio = inicio,
                HoraFim = fim
            }));

        _repoMock.Verify(r => r.AtualizarExpediente(It.IsAny<Expediente>()), Times.Never);
    }

    [Fact]
    public async Task AtualizarExpediente_ComAgendamentoFuturoDentroDoNovoHorario_DevePermitir()
    {
        ConfigurarExpedienteDeTerca();
        ConfigurarAgendamentoFuturo(10);

        var resultado = await _service.AtualizarExpediente(10, new RequestAtualizarExpediente
        {
            HoraInicio = "08:00",
            HoraFim = "11:00"
        });

        Assert.NotNull(resultado);
        Assert.Equal("08:00", resultado!.HoraInicio);
    }

    [Fact]
    public async Task RemoverExpediente_ComAgendamentoFuturoNoDia_DeveLancarInvalidOperation()
    {
        ConfigurarExpedienteDeTerca();
        ConfigurarAgendamentoFuturo(10);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RemoverExpediente(10));

        _repoMock.Verify(r => r.RemoverExpediente(It.IsAny<Expediente>()), Times.Never);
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
    public async Task CriarExpediente_ComHorarioInvalido_DeveInformarCampoComErro()
    {
        var request = new RequestCriarExpediente
        {
            DiaSemana = DayOfWeek.Monday,
            HoraInicio = "8:00",
            HoraFim = "18:00"
        };

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CriarExpediente(request));

        Assert.Equal(nameof(request.HoraInicio), exception.ParamName);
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