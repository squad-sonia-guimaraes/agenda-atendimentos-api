using AgendaAtendimentos.Data;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaAtendimentos.Repositories;

public class ProfissionalRepository : IProfissionalRepository
{
    private readonly AppDbContext _db;

    public ProfissionalRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task CadastrarAsync(Profissional profissional, CancellationToken ct = default)
    {
        await _db.Profissionais.AddAsync(profissional);
    }

    public Task<Profissional?> BuscarPorEmailAsync(string email, CancellationToken ct = default)
    {
        return _db.Profissionais
            .FirstOrDefaultAsync(profissional => profissional.Email == email);
    }

    public Task<Profissional?> BuscarPorIdAsync(int profissionalId)
    {
        return _db.Profissionais
            .FirstOrDefaultAsync(profissional =>
                profissional.ProfissionalId == profissionalId);
    }

    public Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
    {
        return _db.Profissionais
            .AnyAsync(profissional => profissional.Email == email);
    }

    public Task SalvarAsync()
    {
        return _db.SaveChangesAsync();
    }
}