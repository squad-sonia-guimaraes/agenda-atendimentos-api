using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Mappings;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IServicoRepository _servicoRepository;
    private readonly IExpedienteRepository _expedienteRepository;
    private readonly TimeProvider _timeProvider;

    public AgendamentoService(
        IAgendamentoRepository agendamentoRepository,
        IClienteRepository clienteRepository,
        IServicoRepository servicoRepository,
        IExpedienteRepository expedienteRepository,
        TimeProvider timeProvider)
    {
        _agendamentoRepository = agendamentoRepository;
        _clienteRepository = clienteRepository;
        _servicoRepository = servicoRepository;
        _expedienteRepository = expedienteRepository;
        _timeProvider = timeProvider;
    }

    public async Task<AgendamentoResponse> CriarAsync(
        CriarAgendamentoRequest request,
        int profissionalId)
    {
        if (request.HorarioInicio is null)
        {
            throw new ArgumentException(
                "O horário de início é obrigatório.",
                nameof(CriarAgendamentoRequest.HorarioInicio));
        }

        var horarioInicio = request.HorarioInicio.Value;

        if (horarioInicio.Kind != DateTimeKind.Unspecified)
        {
            throw new ArgumentException(
                "Informe o horário sem fuso horário, no formato 2026-11-03T10:00:00.",
                nameof(CriarAgendamentoRequest.HorarioInicio));
        }

        var agora = _timeProvider.GetLocalNow().DateTime;

        if (horarioInicio <= agora)
        {
            throw new ArgumentException(
                "Não é possível agendar em uma data ou horário que já passou.",
                nameof(CriarAgendamentoRequest.HorarioInicio));
        }

        var cliente = await _clienteRepository.BuscarPorIdAsync(
            request.ClienteId, profissionalId);

        if (cliente is null)
        {
            throw new ArgumentException(
                "Cliente não encontrado.",
                nameof(CriarAgendamentoRequest.ClienteId));
        }

        var servico = await _servicoRepository.BuscarPorIdAsync(
            request.ServicoId, profissionalId);

        if (servico is null)
        {
            throw new ArgumentException(
                "Serviço não encontrado.",
                nameof(CriarAgendamentoRequest.ServicoId));
        }

        var horarioFim = CalcularHorarioFim(horarioInicio, servico.DuracaoMinutos);

        await ValidarExpedienteAsync(horarioInicio, horarioFim, profissionalId);

        var possuiConflito = await _agendamentoRepository.VerificarConflitoAsync(
            horarioInicio, horarioFim, profissionalId);

        if (possuiConflito)
        {
            throw new InvalidOperationException(
                "Já existe um agendamento nesse horário.");
        }

        var agendamento = new Agendamento
        {
            ProfissionalId = profissionalId,
            ClienteId = cliente.ClienteId,
            Cliente = cliente,
            ServicoId = servico.ServicoId,
            Servico = servico,
            HorarioInicio = horarioInicio,
            HorarioFim = horarioFim,
            ValorAtendimento = servico.Preco,
            StatusAgendamento = StatusAgendamento.Agendado
        };

        await _agendamentoRepository.CadastrarAsync(agendamento);
        await _agendamentoRepository.SalvarAlteracoesAsync();

        return agendamento.ToAgendamentoResponse();
    }

    public async Task<AgendamentoResponse> BuscarPorIdAsync(
        int agendamentoId,
        int profissionalId)
    {
        var agendamento = await _agendamentoRepository.BuscarDetalhesPorIdAsync(
            agendamentoId, profissionalId);

        if (agendamento is null)
        {
            throw new KeyNotFoundException("Agendamento não encontrado.");
        }

        return agendamento.ToAgendamentoResponse();
    }

    public async Task<List<AgendamentoResponse>> ListarAgendaDoDiaAsync(
        DateOnly data,
        int profissionalId)
    {
        var agendamentos = await _agendamentoRepository.ListarPorDataAsync(
            data.ToDateTime(TimeOnly.MinValue), profissionalId);

        return agendamentos
            .Select(a => a.ToAgendamentoResponse())
            .ToList();
    }

    public static DateTime CalcularHorarioFim(DateTime horarioInicio, int duracaoMinutos)
    {
        return horarioInicio.AddMinutes(duracaoMinutos);
    }

    private async Task ValidarExpedienteAsync(
        DateTime horarioInicio,
        DateTime horarioFim,
        int profissionalId)
    {
        var expedientes = await _expedienteRepository.ObterPorProfissionalId(profissionalId);

        var expedienteDoDia = expedientes
            .FirstOrDefault(e => e.DiaSemana == horarioInicio.DayOfWeek);

        if (expedienteDoDia is null)
        {
            throw new ArgumentException(
                "Não há expediente nesse dia da semana.",
                nameof(CriarAgendamentoRequest.HorarioInicio));
        }

        var inicioExpediente = horarioInicio.Date + expedienteDoDia.HoraInicio.ToTimeSpan();
        var fimExpediente = horarioInicio.Date + expedienteDoDia.HoraFim.ToTimeSpan();

        if (horarioInicio < inicioExpediente || horarioFim > fimExpediente)
        {
            throw new ArgumentException(
                $"O atendimento precisa caber no expediente das " +
                $"{expedienteDoDia.HoraInicio:HH:mm} às {expedienteDoDia.HoraFim:HH:mm}.",
                nameof(CriarAgendamentoRequest.HorarioInicio));
        }
    }
}