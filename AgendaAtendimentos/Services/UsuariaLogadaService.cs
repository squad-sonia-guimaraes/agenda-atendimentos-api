using System.Security.Claims;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AgendaAtendimentos.Services;

public sealed class UsuariaLogadaService(IHttpContextAccessor httpContextAccessor) : IUsuariaLogadaService
{
    public int ObterProfissionalId()
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException("Profissional não autenticada.");

        var idClaim = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                      ?? user.FindFirstValue("sub")
                      ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idClaim, out var profissionalId) || profissionalId <= 0)
            throw new UnauthorizedAccessException("Identificador da profissional não encontrado no token.");

        return profissionalId;
    }
}