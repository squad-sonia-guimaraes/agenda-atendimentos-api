using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IServicoRepository
{
    Task CadastrarAsync(Servico servico);

    Task<List<Servico>> ListarTodosAsync(int profissionalId);

    Task<Servico?> BuscarPorIdAsync(int servicoId, int profissionalId);

    Task<bool> ExisteServicoDuplicadoAsync(
        string nomeServico,
        int duracaoMinutos,
        decimal preco,
        int profissionalId,
        int? ignorarServicoId = null);

    // Também usado para a exclusão lógica (Ativo = false)
    void Atualizar(Servico servico);

    Task SalvarAsync();
}