using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IAgendamentoRepository
{
    Task<Agendamento?> BuscarPorIdAsync(
        int agendamentoId,
        int profissionalId);

    Task<bool> ClientePossuiAgendamentosAsync(
        int clienteId,
        int profissionalId);

    // TODO: Revisar se a busca retorna uma entidade rastreada para persistir a mudança de status
    Task SalvarAlteracoesAsync();
}