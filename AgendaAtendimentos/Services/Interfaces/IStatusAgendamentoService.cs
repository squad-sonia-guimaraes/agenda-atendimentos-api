using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IStatusAgendamentoService
{
    void ValidarTransicaoStatus(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus);

    Task<StatusAgendamentoResponse> AtualizarStatusAsync(
        int agendamentoId,
        AtualizarStatusAgendamentoRequest request,
        int profissionalId);
}