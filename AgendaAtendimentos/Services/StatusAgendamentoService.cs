using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class StatusAgendamentoService : IStatusAgendamentoService
{
    public void ValidarTransicaoStatus(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus)
    {
        // Verifica se os valores existem
        if (!Enum.IsDefined(statusAtual) || !Enum.IsDefined(novoStatus))
            throw new ArgumentException("O status informado é inválido.");

        // Somente agendamentos com 'Agendado' podem ser alterados
        if (statusAtual != StatusAgendamento.Agendado)
            throw new InvalidOperationException("Não é permitido alterar o status de um agendamento finalizado.");

        // Verifica se o novo status é permitido
        if (novoStatus != StatusAgendamento.Concluido &&
            novoStatus != StatusAgendamento.Cancelado &&
            novoStatus != StatusAgendamento.Faltou)
        {
            throw new InvalidOperationException($"Não é permitido alterar o status para {novoStatus}.");
        }
    }
}