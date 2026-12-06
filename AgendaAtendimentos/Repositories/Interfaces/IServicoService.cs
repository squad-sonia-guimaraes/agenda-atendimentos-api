using AgendaAtendimentos.DTOs.Servico;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IServicoService
{
    Task<ServicoResponse> CadastrarAsync(
        CriarServicoRequest request,
        int profissionalId);

    Task<List<ServicoResponse>> ListarTodosAsync(
        int profissionalId);

    Task<ServicoResponse> BuscarPorIdAsync(
        int servicoId,
        int profissionalId);

    Task<ServicoResponse> AtualizarAsync(
        int servicoId,
        AtualizarServicoRequest request,
        int profissionalId);

    // TODO:  Confirmar ServicoPossuiAgendamentosAsync no Repository -> bloquear a exclusão de serviços com agendamentos
    Task ExcluirAsync(
        int servicoId,
        int profissionalId);
}