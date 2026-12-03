using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgendaAtendimentos.Configuration;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Exceptions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace AgendaAtendimentos.Services;

public class AuthService(
    IProfissionalRepository repository,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<AuthResponseDTO> CadastrarAsync(
        CadastroProfissionalRequestDTO request, CancellationToken ct = default)
    {
        var email = NormalizarEmail(request.Email);

        if (await repository.EmailExisteAsync(email, ct))
            throw new EmailJaCadastradoException();

        var profissional = new Profissional
        {
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.EnhancedHashPassword(request.Senha)
        };

        try
        {
            await repository.CadastrarAsync(profissional, ct);
        }
        catch (DbUpdateException)
        {
            // Race condition: outro request cadastrou o mesmo e-mail entre
            // a verificação e o INSERT. O índice único é a garantia final.
            if (await repository.EmailExisteAsync(email, ct))
                throw new EmailJaCadastradoException();

            throw;
        }

        return MontarResposta(profissional);
    }

    public async Task<AuthResponseDTO> LoginAsync(
        LoginRequestDTO request, CancellationToken ct = default)
    {
        var email = NormalizarEmail(request.Email);
        var profissional = await repository.BuscarPorEmailAsync(email, ct);

        if (profissional is null || !BCrypt.Net.BCrypt.EnhancedVerify(request.Senha, profissional.SenhaHash))
            throw new CredenciaisInvalidasException();

        return MontarResposta(profissional);
    }

    public (string Token, DateTime ExpiraEm) GerarTokenJwt(Profissional profissional)
    {
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoMinutos);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtClaimNames.Sub, profissional.ProfissionalId.ToString()),
                new Claim(JwtClaimNames.Email, profissional.Email),
                new Claim(JwtClaimNames.Name, profissional.Nome),
                new Claim(JwtClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expiraEm);
    }

    private AuthResponseDTO MontarResposta(Profissional profissional)
    {
        var (token, expiraEm) = GerarTokenJwt(profissional);

        return new AuthResponseDTO(
            profissional.ProfissionalId,
            profissional.Nome,
            profissional.Email,
            token,
            expiraEm);
    }

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}