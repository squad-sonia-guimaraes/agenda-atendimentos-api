using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Mappings;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class StatusAgendamentoService : IStatusAgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly TimeProvider _timeProvider;

    public StatusAgendamentoService(
        IAgendamentoRepository agendamentoRepository,
        TimeProvider timeProvider)
    {
        _agendamentoRepository = agendamentoRepository;
        _timeProvider = timeProvider;
    }

    public async Task<StatusAgendamentoResponse> AtualizarStatusAsync(
        int agendamentoId,
        AtualizarStatusAgendamentoRequest request,
        int profissionalId)
    {
        if (request.StatusAgendamento is not { } novoStatus)
            throw new ArgumentException("O status do agendamento é obrigatório.");

        // Busca somente agendamentos da profissional 
        var agendamento = await _agendamentoRepository.BuscarPorIdAsync(
            agendamentoId,
            profissionalId);

        if (agendamento is null) throw new KeyNotFoundException($"Agendamento {agendamentoId} não encontrado");

        ValidarTransicaoStatus(agendamento.StatusAgendamento, novoStatus);

        // Concluído e Faltou só fazem sentido depois que o atendimento começou.
        // Cancelar continua permitido a qualquer momento.
        var agora = _timeProvider.GetLocalNow().DateTime;

        if ((novoStatus == StatusAgendamento.Concluido || novoStatus == StatusAgendamento.Faltou) &&
            agendamento.HorarioInicio > agora)
        {
            throw new InvalidOperationException(
                "Só é possível marcar como Concluído ou Faltou depois do horário de início do atendimento.");
        }

        agendamento.StatusAgendamento = novoStatus;

        await _agendamentoRepository.SalvarAlteracoesAsync();

        return agendamento.ToResponse();
    }

    public void ValidarTransicaoStatus(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus)
    {
        if (!Enum.IsDefined(statusAtual) || !Enum.IsDefined(novoStatus)) throw new ArgumentException("O status informado é inválido");

        // Somente agendamentos com 'Agendado' podem ser alterados
        if (statusAtual != StatusAgendamento.Agendado) throw new InvalidOperationException("Não é permitido alterar o status de um agendamento JÁ finalizado");

        // Verifica se o novo status é permitido
        if (novoStatus != StatusAgendamento.Concluido &&
            novoStatus != StatusAgendamento.Cancelado &&
            novoStatus != StatusAgendamento.Faltou)
        {
            throw new InvalidOperationException($"Não é permitido alterar o status para {novoStatus}.");
        }
    }
}