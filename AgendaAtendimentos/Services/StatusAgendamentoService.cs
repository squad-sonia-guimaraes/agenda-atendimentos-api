using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Mappings;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class StatusAgendamentoService : IStatusAgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;

    public StatusAgendamentoService(IAgendamentoRepository agendamentoRepository)
    {
        _agendamentoRepository = agendamentoRepository;
    }

    public async Task<StatusAgendamentoResponse> AtualizarStatusAsync(
        int agendamentoId,
        AtualizarStatusAgendamentoRequest request,
        int profissionalId)
    {
        if (request.StatusAgendamento is not { } novoStatus)
            throw new ArgumentException("O status do agendamento é obrigatório.");

        // TODO: Revisar as assinaturas do repository e o nome da propriedade de status
        var agendamento = await _agendamentoRepository.BuscarPorIdAsync(
            agendamentoId, profissionalId);

        if (agendamento == null) throw new KeyNotFoundException($"Agendamento {agendamentoId} não encontrado.");

        ValidarTransicaoStatus(agendamento.StatusAgendamento, novoStatus);

        agendamento.StatusAgendamento = novoStatus;
        await _agendamentoRepository.SalvarAlteracoesAsync();

        return agendamento.ToResponse();
    }

    public void ValidarTransicaoStatus(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus)
    {
        if (!Enum.IsDefined(novoStatus)) throw new ArgumentException("O status informado é inválido.");

        if (statusAtual != StatusAgendamento.Agendado) throw new InvalidOperationException("Não é permitido alterar o status de um agendamento finalizado.");

        if (novoStatus is not (StatusAgendamento.Concluido
            or StatusAgendamento.Cancelado
            or StatusAgendamento.Faltou))
        {
            throw new InvalidOperationException($"Não é permitido alterar o status para {novoStatus}.");
        }
    }
}