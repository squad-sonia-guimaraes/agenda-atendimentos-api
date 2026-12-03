using System.Globalization;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace MinhaApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Retorna o ProfissionalId do token autenticado (claim "sub").
    /// Lança <see cref="UnauthorizedAccessException"/> se a claim não existir ou for inválida.
    /// </summary>
    public static int ObterProfissionalId(this ClaimsPrincipal user)
    {
        if (user.TentarObterProfissionalId(out var profissionalId))
            return profissionalId;

        throw new UnauthorizedAccessException("Token sem identificação válida da profissional.");
    }

    public static bool TentarObterProfissionalId(this ClaimsPrincipal user, out int profissionalId)
    {
        // Como MapInboundClaims = false, a claim continua como "sub".
        // O fallback para NameIdentifier cobre tokens emitidos por outros fluxos.
        var valor = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(valor, NumberStyles.None, CultureInfo.InvariantCulture, out profissionalId)
               && profissionalId > 0;
    }
}