using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IClienteRepository
{
    // Para que cada profissional visualize somente seus próprios dados
    // Clientes excluídas (Ativo = false) não aparecem nas consultas
    Task<List<Cliente>> ListarTodosAsync(int profissionalId); // Lista clientes de uma profissional 
    Task<Cliente?> BuscarPorIdAsync(int clienteId, int profissionalId); // Busca cliente por ID e profissional
    Task<bool> ExisteClienteDuplicadoAsync(string nomeCliente, string telefone, int profissionalId, int? ignorarClienteId = null);
    Task CadastrarAsync(Cliente cliente); // Adiciona novo cliente
    void Atualizar(Cliente cliente); // Alterar ou inativa um cliente
    Task SalvarAsync();
}