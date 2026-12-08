using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IAgendamentoRepository
{
    Task CadastrarAsync(Agendamento agendamento);

    Task<List<Agendamento>> ListarPorDataAsync(
        DateTime data,
        int profissionalId);

    Task<Agendamento?> BuscarPorIdAsync(
        int agendamentoId,
        int profissionalId);

    Task<Agendamento?> BuscarDetalhesPorIdAsync(
        int agendamentoId,
        int profissionalId);

    Task<bool> VerificarConflitoAsync(
        DateTime horarioInicio,
        DateTime horarioFim,
        int profissionalId);

    // Compartilhado com o CRUD de clientes
    Task<bool> ClientePossuiAgendamentosAsync(
        int clienteId,
        int profissionalId);

    // Compartilhado com o CRUD de serviços
    Task<bool> ServicoPossuiAgendamentosAsync(
        int servicoId,
        int profissionalId);

    Task<IReadOnlyList<Agendamento>> ListarConcluidosPorMesAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default);

    Task SalvarAlteracoesAsync();
}
