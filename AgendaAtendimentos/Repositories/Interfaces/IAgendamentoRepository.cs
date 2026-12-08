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

    // Cliente + Servico para montar a resposta
    Task<Agendamento?> BuscarDetalhesPorIdAsync(
        int agendamentoId,
        int profissionalId);

    Task<bool> VerificarConflitoAsync(
        DateTime horarioInicio,
        DateTime horarioFim,
        int profissionalId);

    // Compartilha com o CRUD clientes
    Task<bool> ClientePossuiAgendamentosAsync(
        int clienteId,
        int profissionalId);

    // Compartilha com o CRUD servicos.
    Task<bool> ServicoPossuiAgendamentosAsync(
        int servicoId,
        int profissionalId);

    Task<IReadOnlyList<Agendamento>> ListarConcluidosPorMesAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default);

    // Persiste as alteracoes
    Task SalvarAlteracoesAsync();
}