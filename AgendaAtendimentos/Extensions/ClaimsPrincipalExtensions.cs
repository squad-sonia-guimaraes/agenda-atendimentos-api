using System.Globalization;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AgendaAtendimentos.Extensions;

public static class ClaimsPrincipalExtensions
{

    public static int ObterProfissionalId(this ClaimsPrincipal user)
    {
        if (user.TentarObterProfissionalId(out var profissionalId))
            return profissionalId;

        throw new UnauthorizedAccessException("Token sem identificação válida da profissional.");
    }

    public static bool TentarObterProfissionalId(this ClaimsPrincipal user, out int profissionalId)
    {
        var valor = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(
            valor,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out profissionalId)
            && profissionalId > 0;
    }
}