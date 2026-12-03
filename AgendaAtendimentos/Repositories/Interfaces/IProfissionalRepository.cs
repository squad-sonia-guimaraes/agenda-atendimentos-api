using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IProfissionalRepository
{
    Task CadastrarAsync(Profissional profissional, CancellationToken ct = default);

    Task<Profissional?> BuscarPorEmailAsync(string email, CancellationToken ct = default);

    Task<Profissional?> BuscarPorIdAsync(int profissionalId);

    Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);

    Task SalvarAsync();
}