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
            .Where(s => s.ProfissionalId == profissionalId && s.Ativo)
            .ToListAsync();
    }

    public async Task<Servico?> BuscarPorIdAsync(
        int servicoId,
        int profissionalId)
    {
        return await _db.Servicos
            .FirstOrDefaultAsync(s =>
                s.ServicoId == servicoId &&
                s.ProfissionalId == profissionalId &&
                s.Ativo);
    }

    public async Task<bool> ExisteServicoDuplicadoAsync(
        string nomeServico,
        int duracaoMinutos,
        decimal preco,
        int profissionalId,
        int? ignorarServicoId = null)
    {
        var nome = NormalizarNome(nomeServico);

        var nomesComMesmaDuracaoEPreco = await _db.Servicos
            .Where(s =>
                s.ProfissionalId == profissionalId &&
                s.Ativo &&
                s.DuracaoMinutos == duracaoMinutos &&
                s.Preco == preco &&
                (ignorarServicoId == null || s.ServicoId != ignorarServicoId))
            .Select(s => s.NomeServico)
            .ToListAsync();

        // Compara em memória para também pegar registros antigos salvos com espaços repetidos
        return nomesComMesmaDuracaoEPreco.Any(s => NormalizarNome(s) == nome);
    }

    public void Atualizar(Servico servico)
    {
        _db.Servicos.Update(servico);
    }

    public async Task SalvarAsync()
    {
        await _db.SaveChangesAsync();
    }

    private static string NormalizarNome(string nome)
    {
        return string.Join(
            " ",
            nome.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToLowerInvariant();
    }
}