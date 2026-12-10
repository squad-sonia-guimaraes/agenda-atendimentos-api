using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Data;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;

namespace AgendaAtendimentos.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _db;

    public ClienteRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Cliente>> ListarTodosAsync(int profissionalId)
    {
        return _db.Clientes
            .Where(c => c.ProfissionalId == profissionalId && c.Ativo)
            .OrderBy(c => c.NomeCliente)
            .ThenBy(c => c.ClienteId)
            .ToListAsync();
    }

    public Task<Cliente?> BuscarPorIdAsync(int clienteId, int profissionalId)
    {
        return _db.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.ProfissionalId == profissionalId && c.Ativo);
    }

    public async Task<bool> ExisteClienteDuplicadoAsync(
        string nomeCliente,
        string telefone,
        int profissionalId,
        int? ignorarClienteId = null)
    {
        var nome = NormalizarNome(nomeCliente);
        var digitos = SomenteDigitos(telefone);

        var clientes = await _db.Clientes
            .Where(c =>
                c.ProfissionalId == profissionalId &&
                c.Ativo &&
                (ignorarClienteId == null || c.ClienteId != ignorarClienteId))
            .Select(c => new { c.NomeCliente, c.Telefone })
            .ToListAsync();

        // Compara em memória: pega registros antigos com espaços repetidos
        // e telefones com máscara, como "(11) 98888-7777" e "11988887777"
        return clientes.Any(c =>
            NormalizarNome(c.NomeCliente) == nome &&
            SomenteDigitos(c.Telefone) == digitos);
    }

    private static string NormalizarNome(string nome)
    {
        return string.Join(
            " ",
            nome.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToLowerInvariant();
    }

    private static string SomenteDigitos(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    public async Task CadastrarAsync(Cliente cliente)
    {
        await _db.Clientes.AddAsync(cliente);
    }

    public void Atualizar(Cliente cliente)
    {
        _db.Clientes.Update(cliente);
    }

    public Task SalvarAsync()
    {
        return _db.SaveChangesAsync();
    }
}