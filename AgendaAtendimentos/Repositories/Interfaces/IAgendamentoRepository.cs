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

    // Compartilha com o CRUD clientes.
    // Só conta agendamentos com status Agendado (Concluído, Cancelado e Faltou não bloqueiam a exclusão).
    Task<bool> ClientePossuiAgendamentosPendentesAsync(
        int clienteId,
        int profissionalId);

    // Compartilha com o CRUD servicos. Mesma regra de status acima.
    Task<bool> ServicoPossuiAgendamentosPendentesAsync(
        int servicoId,
        int profissionalId);

    Task<IReadOnlyList<Agendamento>> ObterConcluidosPorMesAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default);

    // Agendamentos com status Agendado a partir de uma data (usado ao alterar/remover expediente)
    Task<List<Agendamento>> ListarPendentesAPartirDeAsync(
        DateTime aPartirDe,
        int profissionalId);

    // Persiste as alteracoes
    Task SalvarAlteracoesAsync();
}