using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IServicoRepository
{
    Task CadastrarAsync(Servico servico);

    Task<List<Servico>> ListarTodosAsync(int profissionalId);

    Task<Servico?> BuscarPorIdAsync(int servicoId, int profissionalId);

    void Atualizar(Servico servico);

    void Excluir(Servico servico);

    Task SalvarAsync();
}