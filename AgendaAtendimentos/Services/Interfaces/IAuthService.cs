using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDTO> CadastrarAsync(
        CadastroProfissionalRequestDTO request,
        CancellationToken ct = default);

    Task<AuthResponseDTO> LoginAsync(
        LoginRequestDTO request,
        CancellationToken ct = default);

    (string Token, DateTime ExpiraEm) GerarTokenJwt(
        Profissional profissional);
}