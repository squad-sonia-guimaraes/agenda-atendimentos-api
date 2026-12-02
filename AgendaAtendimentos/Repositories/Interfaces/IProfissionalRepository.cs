using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces;

public interface IProfissionalRepository
{
    Task CadastrarAsync(Profissional profissional);

    Task<Profissional?> BuscarPorEmailAsync(string email);

    Task<Profissional?> BuscarPorIdAsync(int profissionalId);

    Task<bool> EmailExisteAsync(string email);

    Task SalvarAsync();
}