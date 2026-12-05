using AgendaAtendimentos.Data;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Repositories;

public class ServicoRepository : IServicoRepository
{
    private readonly AppDbContext _db;

    public ServicoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task CadastrarAsync(Servico servico)
    {
        await _db.Servicos.AddAsync(servico);
    }

    public async Task<List<Servico>> ListarTodosAsync(int profissionalId)
    {
        return await _db.Servicos
            .AsNoTracking()
            .Where(s => s.ProfissionalId == profissionalId)
            .ToListAsync();
    }

    public async Task<Servico?> BuscarPorIdAsync(
        int servicoId,
        int profissionalId)
    {
        return await _db.Servicos
            .FirstOrDefaultAsync(s =>
                s.ServicoId == servicoId &&
                s.ProfissionalId == profissionalId);
    }

    public void Atualizar(Servico servico)
    {
        _db.Servicos.Update(servico);
    }

    public void Excluir(Servico servico)
    {
        _db.Servicos.Remove(servico);
    }

    public async Task SalvarAsync()
    {
        await _db.SaveChangesAsync();
    }
}