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

    public async Task<Profissional> CadastrarAsync(Profissional profissional, CancellationToken cancellationToken)
    {
        await _db.Profissionais.AddAsync(profissional, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return profissional;
    }

    public Task<Profissional?> BuscarPorEmailAsync(string email, CancellationToken ct = default)
    {
        return _db.Profissionais
            .FirstOrDefaultAsync(profissional => profissional.Email == email, ct);
    }

    public Task<Profissional?> BuscarPorIdAsync(int profissionalId, CancellationToken ct = default)
    {
        return _db.Profissionais
            .FirstOrDefaultAsync(profissional =>
                profissional.ProfissionalId == profissionalId, ct);
    }


    public Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
    {
        return _db.Profissionais
            .AnyAsync(profissional => profissional.Email == email, ct);
    }

    public Task SalvarAsync()
    {
        return _db.SaveChangesAsync();
    }
}