using Microsoft.EntityFrameworkCore;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Data;

namespace AgendaAtendimentos.Repositories;

public class ProfissionalRepository(AppDbContext context) : IProfissionalRepository
{
    public async Task<Profissional> CadastrarAsync(Profissional profissional, CancellationToken ct = default)
    {
        profissional.Email = Normalizar(profissional.Email);

        await context.Profissionais.AddAsync(profissional, ct);
        await context.SaveChangesAsync(ct);

        return profissional;
    }

    public async Task<Profissional?> BuscarPorEmailAsync(string email, CancellationToken ct = default)
    {
        var emailNormalizado = Normalizar(email);

        return await context.Profissionais
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Email == emailNormalizado, ct);
    }

    public async Task<Profissional?> BuscarPorIdAsync(int profissionalId, CancellationToken ct = default)
    {
        return await context.Profissionais
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProfissionalId == profissionalId, ct);
    }

    public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
    {
        var emailNormalizado = Normalizar(email);

        return await context.Profissionais
            .AnyAsync(p => p.Email == emailNormalizado, ct);
    }

    private static string Normalizar(string email) => email.Trim().ToLowerInvariant();
}