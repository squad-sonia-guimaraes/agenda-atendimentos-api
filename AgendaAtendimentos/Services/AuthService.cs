using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using AgendaAtendimentos.Configuration;
using AgendaAtendimentos.Domain.Entities;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Infrastructure.Repositories;
using AgendaAtendimentos.Services.Exceptions;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class AuthService(
    IProfissionalRepository repository,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    // Hash fictício usado para manter o tempo de resposta parecido
    // quando o e-mail não existe (evita enumeração de contas por timing).
    private static readonly string HashFicticio =
        BCrypt.Net.BCrypt.EnhancedHashPassword("senha-ficticia-para-timing");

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
        var profissional = await repository.BuscarPorEmailAsync(request.Email, ct);

        // Sempre executa uma verificação de hash, exista o e-mail ou não.
        var hash = profissional?.SenhaHash ?? HashFicticio;
        var senhaValida = BCrypt.Net.BCrypt.EnhancedVerify(request.Senha, hash);

        // Erro único e genérico: não revela se o e-mail ou a senha falhou.
        if (profissional is null || !senhaValida)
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
                new Claim(JwtRegisteredClaimNames.Sub, profissional.ProfissionalId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, profissional.Email),
                new Claim(JwtRegisteredClaimNames.Name, profissional.Nome),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwt.Key)),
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