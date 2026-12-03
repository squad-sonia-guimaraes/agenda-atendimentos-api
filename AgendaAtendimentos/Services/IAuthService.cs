using AgendaAtendimentos.Domain.Entities;
using AgendaAtendimentos.DTOs.Auth;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IAuthService
{
    /// <exception cref="Exceptions.EmailJaCadastradoException"/>
    Task<AuthResponseDTO> CadastrarAsync(CadastroProfissionalRequestDTO request, CancellationToken ct = default);

    /// <exception cref="Exceptions.CredenciaisInvalidasException"/>
    Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request, CancellationToken ct = default);

    (string Token, DateTime ExpiraEm) GerarTokenJwt(Profissional profissional);
}