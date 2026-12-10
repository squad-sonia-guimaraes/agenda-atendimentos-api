using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Tests.Infrastructure;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class AgendamentoServiceTests
{
    private const int ProfissionalId = 1;

    // 02/11/2026 e uma segunda-feira (mesmo exemplo da regra 6 do enunciado)
    private static readonly DateTime Segunda = new(2026, 11, 2);

    private readonly Mock<IAgendamentoRepository> _agendamentoRepoMock = new();
    private readonly Mock<IClienteRepository> _clienteRepoMock = new();
    private readonly Mock<IServicoRepository> _servicoRepoMock = new();
    private readonly Mock<IExpedienteRepository> _expedienteRepoMock = new();
    private readonly AgendamentoService _service;

    private readonly Cliente _cliente = new()
    {
        ClienteId = 1,
        ProfissionalId = ProfissionalId,
        NomeCliente = "Fernanda",
        Telefone = "(11) 99999-0000"
    };

    private readonly Servico _servico = new()
    {
        ServicoId = 1,
        ProfissionalId = ProfissionalId,
        NomeServico = "Manicure",
        DuracaoMinutos = 45,
        Preco = 80m
    };

    public AgendamentoServiceTests()
    {
        _clienteRepoMock
            .Setup(r => r.BuscarPorIdAsync(_cliente.ClienteId, ProfissionalId))
            .ReturnsAsync(_cliente);

        _servicoRepoMock
            .Setup(r => r.BuscarPorIdAsync(_servico.ServicoId, ProfissionalId))
            .ReturnsAsync(_servico);

        // Expediente padrao: segunda-feira das 09:00 as 12:00
        _expedienteRepoMock
            .Setup(r => r.ObterPorProfissionalId(ProfissionalId))
            .ReturnsAsync(new List<Expediente>
            {
                new()
                {
                    Id = 1,
                    ProfissionalId = ProfissionalId,
                    DiaSemana = DayOfWeek.Monday,
                    HoraInicio = new TimeOnly(9, 0),
                    HoraFim = new TimeOnly(12, 0)
                }
            });

        _agendamentoRepoMock
            .Setup(r => r.VerificarConflitoAsync(
                It.IsAny<DateTime>(), It.IsAny<DateTime>(), ProfissionalId))
            .ReturnsAsync(false);

        _service = new AgendamentoService(
            _agendamentoRepoMock.Object,
            _clienteRepoMock.Object,
            _servicoRepoMock.Object,
            _expedienteRepoMock.Object,
            new TimeProviderFixo(TimeProviderFixo.AgoraPadrao));
    }

    private CriarAgendamentoRequest CriarRequest(DateTime horarioInicio) => new()
    {
        ClienteId = _cliente.ClienteId,
        ServicoId = _servico.ServicoId,
        HorarioInicio = horarioInicio
    };

    // ---------- Calculo do horario de fim (regra 3) ----------

    [Theory]
    [InlineData(10, 0, 45, 10, 45)] // exemplo do enunciado: 10:00 + 45 min = 10:45
    [InlineData(9, 30, 60, 10, 30)]
    [InlineData(11, 55, 5, 12, 0)]
    public void CalcularHorarioFim_DeveSomarADuracaoAoInicio(
        int horaInicio, int minutoInicio, int duracao, int horaFim, int minutoFim)
    {
        var inicio = Segunda.AddHours(horaInicio).AddMinutes(minutoInicio);

        var fim = AgendamentoService.CalcularHorarioFim(inicio, duracao);

        Assert.Equal(Segunda.AddHours(horaFim).AddMinutes(minutoFim), fim);
    }

    // ---------- Criacao com sucesso (regras 3 e 4) ----------

    [Fact]
    public async Task CriarAsync_ComDadosValidos_DeveCalcularFimCopiarPrecoENascerAgendado()
    {
        Agendamento? salvo = null;
        _agendamentoRepoMock
            .Setup(r => r.CadastrarAsync(It.IsAny<Agendamento>()))
            .Callback<Agendamento>(a => salvo = a)
            .Returns(Task.CompletedTask);

        var resposta = await _service.CriarAsync(
            CriarRequest(Segunda.AddHours(10)), ProfissionalId);

        Assert.Equal(Segunda.AddHours(10), resposta.HorarioInicio);
        Assert.Equal(Segunda.AddHours(10).AddMinutes(45), resposta.HorarioFim);
        Assert.Equal(80m, resposta.ValorAtendimento);
        Assert.Equal(StatusAgendamento.Agendado, resposta.StatusAgendamento);
        Assert.Equal("Fernanda", resposta.NomeCliente);
        Assert.Equal("Manicure", resposta.NomeServico);

        Assert.NotNull(salvo);
        Assert.Equal(ProfissionalId, salvo!.ProfissionalId);
        _agendamentoRepoMock.Verify(r => r.SalvarAlteracoesAsync(), Times.Once);
    }

    [Fact]
    public async Task CriarAsync_MudancasPosterioresNoServico_NaoAlteramFimNemPrecoDoAgendamento()
    {
        Agendamento? salvo = null;
        _agendamentoRepoMock
            .Setup(r => r.CadastrarAsync(It.IsAny<Agendamento>()))
            .Callback<Agendamento>(a => salvo = a)
            .Returns(Task.CompletedTask);

        await _service.CriarAsync(CriarRequest(Segunda.AddHours(10)), ProfissionalId);

        // O servico muda depois da criacao (exemplos das regras 3 e 4)
        _servico.Preco = 90m;
        _servico.DuracaoMinutos = 60;

        Assert.Equal(80m, salvo!.ValorAtendimento);
        Assert.Equal(Segunda.AddHours(10).AddMinutes(45), salvo.HorarioFim);
    }

    // ---------- Conflito de horario (regra 1) ----------

    [Fact]
    public async Task CriarAsync_QuandoHaConflito_DeveLancarInvalidOperationExceptionENaoSalvar()
    {
        _agendamentoRepoMock
            .Setup(r => r.VerificarConflitoAsync(
                Segunda.AddHours(10),
                Segunda.AddHours(10).AddMinutes(45),
                ProfissionalId))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CriarAsync(CriarRequest(Segunda.AddHours(10)), ProfissionalId));

        _agendamentoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Agendamento>()), Times.Never);
        _agendamentoRepoMock.Verify(r => r.SalvarAlteracoesAsync(), Times.Never);
    }

    // ---------- Expediente (regra 6) ----------

    [Fact]
    public async Task CriarAsync_QuandoTerminaDepoisDoFimDoExpediente_DeveLancarArgumentException()
    {
        // Exemplo do enunciado: expediente 09:00-12:00, 60 min as 11:30 terminaria 12:30
        _servico.DuracaoMinutos = 60;

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(
                CriarRequest(Segunda.AddHours(11).AddMinutes(30)), ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.HorarioInicio), ex.ParamName);
        _agendamentoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Agendamento>()), Times.Never);
    }

    [Fact]
    public async Task CriarAsync_QuandoComecaAntesDoInicioDoExpediente_DeveLancarArgumentException()
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(
                CriarRequest(Segunda.AddHours(8).AddMinutes(30)), ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.HorarioInicio), ex.ParamName);
    }

    [Fact]
    public async Task CriarAsync_EmDiaSemExpediente_DeveLancarArgumentException()
    {
        // 03/11/2026 e uma terca-feira, sem expediente cadastrado
        var terca = Segunda.AddDays(1);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(CriarRequest(terca.AddHours(10)), ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.HorarioInicio), ex.ParamName);
    }

    [Theory]
    [InlineData(9, 0)]   // comeca exatamente no inicio do expediente
    [InlineData(11, 15)] // 11:15 + 45 min termina exatamente as 12:00
    public async Task CriarAsync_NosLimitesDoExpediente_DeveAceitar(int hora, int minuto)
    {
        var resposta = await _service.CriarAsync(
            CriarRequest(Segunda.AddHours(hora).AddMinutes(minuto)), ProfissionalId);

        Assert.Equal(StatusAgendamento.Agendado, resposta.StatusAgendamento);
    }

    // ---------- Isolamento por profissional (regra 10) ----------

    [Fact]
    public async Task CriarAsync_ComClienteDeOutraProfissional_DeveLancarArgumentExceptionNoCampoClienteId()
    {
        // O repositorio filtra por profissional: cliente de outra profissional volta null
        var request = CriarRequest(Segunda.AddHours(10));
        request.ClienteId = 99;

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(request, ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.ClienteId), ex.ParamName);
    }

    [Fact]
    public async Task CriarAsync_ComServicoDeOutraProfissional_DeveLancarArgumentExceptionNoCampoServicoId()
    {
        var request = CriarRequest(Segunda.AddHours(10));
        request.ServicoId = 99;

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(request, ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.ServicoId), ex.ParamName);
    }

    [Fact]
    public async Task BuscarPorIdAsync_QuandoNaoEncontrado_DeveLancarKeyNotFoundException()
    {
        _agendamentoRepoMock
            .Setup(r => r.BuscarDetalhesPorIdAsync(10, ProfissionalId))
            .ReturnsAsync((Agendamento?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.BuscarPorIdAsync(10, ProfissionalId));
    }

    [Fact]
    public async Task CriarAsync_ComHorarioComFuso_DeveLancarArgumentException()
    {
        var request = CriarRequest(DateTime.SpecifyKind(Segunda.AddHours(10), DateTimeKind.Utc));

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CriarAsync(request, ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.HorarioInicio), ex.ParamName);
        _agendamentoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Agendamento>()), Times.Never);
    }

    // ---------- Data no passado ----------

    [Theory]
    [InlineData(-7, 10, 0)] // segunda-feira da semana anterior
    [InlineData(0, 9, 30)]  // mesmo dia, horário que já passou
    public async Task CriarAsync_ComHorarioNoPassado_DeveLancarArgumentException(
        int dias, int hora, int minuto)
    {
        // "Agora" e segunda-feira 02/11/2026 as 10:00
        var service = new AgendamentoService(
            _agendamentoRepoMock.Object,
            _clienteRepoMock.Object,
            _servicoRepoMock.Object,
            _expedienteRepoMock.Object,
            new TimeProviderFixo(Segunda.AddHours(10)));

        var inicio = Segunda.AddDays(dias).AddHours(hora).AddMinutes(minuto);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CriarAsync(CriarRequest(inicio), ProfissionalId));

        Assert.Equal(nameof(CriarAgendamentoRequest.HorarioInicio), ex.ParamName);
        _agendamentoRepoMock.Verify(r => r.CadastrarAsync(It.IsAny<Agendamento>()), Times.Never);
    }
}