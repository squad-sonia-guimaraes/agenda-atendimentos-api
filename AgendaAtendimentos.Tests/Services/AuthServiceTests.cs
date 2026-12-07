using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgendaAtendimentos.Configuration;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using AgendaAtendimentos.Services.Exceptions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace AgendaAtendimentos.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IProfissionalRepository> _repository;
    private readonly AuthService _service;

    private const string ChaveJwt =
        "ChaveSecretaSuperSeguraParaTestesAutomatizados123456!";

    private const string Emissor = "AgendaAtendimentos.Tests";
    private const string Audiencia = "AgendaAtendimentos.Tests.Clientes";

    public AuthServiceTests()
    {
        _repository = new Mock<IProfissionalRepository>();

        var configuracao = Options.Create(new JwtSettings
        {
            Key = ChaveJwt,
            Issuer = Emissor,
            Audience = Audiencia,
            ExpiracaoMinutos = 60
        });

        _service = new AuthService(_repository.Object, configuracao);
    }

    [Fact]
    public async Task Cadastrar_ComDadosValidos_DeveGerarHashDaSenha()
    {
        const string senha = "SenhaForte@123";

        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Profissional Teste",
            Email = " TESTE@EXAMPLE.COM ",
            Senha = senha
        };

        Profissional? profissionalSalva = null;

        _repository
            .Setup(r => r.EmailExisteAsync(
                "teste@example.com",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repository
            .Setup(r => r.CadastrarAsync(
                It.IsAny<Profissional>(),
                It.IsAny<CancellationToken>()))
            .Callback<Profissional, CancellationToken>(
                (profissional, _) =>
                {
                    profissionalSalva = profissional;
                    profissional.ProfissionalId = 1;
                })
            .ReturnsAsync((Profissional profissional, CancellationToken _) =>
                profissional);

        var resposta = await _service.CadastrarAsync(request);

        Assert.NotNull(profissionalSalva);

        Assert.Equal("teste@example.com", profissionalSalva!.Email);
        Assert.NotEqual(senha, profissionalSalva.SenhaHash);

        Assert.True(BCrypt.Net.BCrypt.EnhancedVerify(
            senha,
            profissionalSalva.SenhaHash));

        Assert.Equal(1, resposta.ProfissionalId);
        Assert.False(string.IsNullOrWhiteSpace(resposta.Token));
    }

    [Fact]
    public async Task Cadastrar_ComEmailDuplicado_DeveLancarExcecao()
    {
        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Profissional Teste",
            Email = "duplicado@example.com",
            Senha = "SenhaForte@123"
        };

        _repository
            .Setup(r => r.EmailExisteAsync(
                request.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<EmailJaCadastradoException>(
            () => _service.CadastrarAsync(request));

        _repository.Verify(
            r => r.CadastrarAsync(
                It.IsAny<Profissional>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public void Cadastro_ComSenhaCurta_DeveFalharNaValidacao()
    {
        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Profissional Teste",
            Email = "teste@example.com",
            Senha = "1234567"
        };

        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);

        Assert.Contains(resultados, resultado =>
            resultado.MemberNames.Contains(nameof(request.Senha)));
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_DeveGerarJwtValido()
    {
        const string senha = "SenhaForte@123";

        var profissional = new Profissional
        {
            ProfissionalId = 10,
            Nome = "Profissional Teste",
            Email = "teste@example.com",
            SenhaHash = BCrypt.Net.BCrypt.EnhancedHashPassword(senha)
        };

        _repository
            .Setup(r => r.BuscarPorEmailAsync(
                profissional.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(profissional);

        var request = new LoginRequestDTO
        {
            Email = profissional.Email,
            Senha = senha
        };

        var resposta = await _service.LoginAsync(request);

        var parametros = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Emissor,

            ValidateAudience = true,
            ValidAudience = Audiencia,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(ChaveJwt)),

            ClockSkew = TimeSpan.Zero
        };

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        var principal = handler.ValidateToken(
            resposta.Token,
            parametros,
            out var tokenValidado);

        Assert.NotNull(tokenValidado);

        Assert.Equal(
            profissional.ProfissionalId.ToString(),
            principal.FindFirst("sub")?.Value);

        Assert.Equal(
            profissional.Email,
            principal.FindFirst("email")?.Value);

        Assert.True(resposta.ExpiraEm > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_ComEmailInexistente_DeveLancarExcecao()
    {
        var request = new LoginRequestDTO
        {
            Email = "inexistente@example.com",
            Senha = "SenhaForte@123"
        };

        _repository
            .Setup(r => r.BuscarPorEmailAsync(
                request.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Profissional?)null);

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(
            () => _service.LoginAsync(request));
    }

    [Fact]
    public async Task Login_ComSenhaIncorreta_DeveLancarExcecao()
    {
        var profissional = new Profissional
        {
            ProfissionalId = 10,
            Nome = "Profissional Teste",
            Email = "teste@example.com",
            SenhaHash = BCrypt.Net.BCrypt.EnhancedHashPassword(
                "SenhaCorreta@123")
        };

        _repository
            .Setup(r => r.BuscarPorEmailAsync(
                profissional.Email,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(profissional);

        var request = new LoginRequestDTO
        {
            Email = profissional.Email,
            Senha = "SenhaErrada@123"
        };

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(
            () => _service.LoginAsync(request));
    }
}