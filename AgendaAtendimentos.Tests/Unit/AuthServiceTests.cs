using AgendaAtendimentos.Configuration;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Services.Exceptions;
using AgendaAtendimentos.Models;
using Microsoft.IdentityModel.Tokens;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AgendaAtendimentos.Tests.Unit;

public class AuthServiceTests
{
    private static readonly JwtSettings Jwt = new()
    {
        Key = "chave-somente-para-testes-unitarios-0123456789",
        Issuer = "AgendaAtendimentos.Tests",
        Audience = "AgendaAtendimentos.Tests.Clientes",
        ExpiracaoMinutos = 60
    };

    private readonly Mock<IProfissionalRepository> _repoMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _repoMock = new Mock<IProfissionalRepository>();
        _service = new AuthService(_repoMock.Object, Options.Create(Jwt));
    }

    [Fact]
    public async Task CadastrarAsync_ComDadosValidos_DeveGravarHashDaSenhaERetornarToken()
    {
        const string senha = "MinhaSenha@123";
        Profissional? salvo = null;

        _repoMock
            .Setup(r => r.EmailExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _repoMock
            .Setup(r => r.CadastrarAsync(It.IsAny<Profissional>(), It.IsAny<CancellationToken>()))
            .Callback<Profissional, CancellationToken>((p, _) =>
            {
                p.ProfissionalId = 42; // simula o ID gerado pelo banco
                salvo = p;
            })
            .ReturnsAsync((Profissional p, CancellationToken _) => p);

        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "  Sonia Guimaraes  ",
            Email = "  Sonia.Guimaraes@Exemplo.COM ",
            Senha = senha
        };

        var resposta = await _service.CadastrarAsync(request);

        Assert.NotNull(salvo);

        Assert.NotEqual(senha, salvo!.SenhaHash);
        Assert.StartsWith("$2", salvo.SenhaHash);
        Assert.True(BCrypt.Net.BCrypt.EnhancedVerify(senha, salvo.SenhaHash));

        Assert.Equal("Sonia Guimaraes", salvo.Nome);
        Assert.Equal("sonia.guimaraes@exemplo.com", salvo.Email);

        // Resposta
        Assert.Equal(42, resposta.ProfissionalId);
        Assert.Equal("sonia.guimaraes@exemplo.com", resposta.Email);
        Assert.False(string.IsNullOrWhiteSpace(resposta.Token));

        _repoMock.Verify(
            r => r.CadastrarAsync(It.IsAny<Profissional>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CadastrarAsync_ComEmailDuplicado_DeveLancarEmailJaCadastradoExceptionENaoGravar()
    {
        _repoMock
            .Setup(r => r.EmailExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Sonia Guimaraes",
            Email = "sonia.guimaraes@exemplo.com",
            Senha = "MinhaSenha@123"
        };

        await Assert.ThrowsAsync<EmailJaCadastradoException>(() =>
            _service.CadastrarAsync(request));

        _repoMock.Verify(
            r => r.CadastrarAsync(It.IsAny<Profissional>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CadastrarAsync_ComCorridaDeEmail_DeveConverterViolacaoDoIndiceUnicoEmEmailDuplicado()
    {
        _repoMock
            .SetupSequence(r => r.EmailExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false)
            .ReturnsAsync(true);

        _repoMock
            .Setup(r => r.CadastrarAsync(It.IsAny<Profissional>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DbUpdateException("Violação do índice único."));

        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Sonia Guimaraes",
            Email = "sonia.guimaraes@exemplo.com",
            Senha = "MinhaSenha@123"
        };

        await Assert.ThrowsAsync<EmailJaCadastradoException>(() =>
            _service.CadastrarAsync(request));
    }

    // ---------- Validação do DTO (senha mínima) ----------

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("1234567")] // 7 caracteres
    public void CadastroRequest_ComSenhaMenorQue8Caracteres_DeveSerInvalido(string senha)
    {
        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Sonia Guimaraes",
            Email = "sonia.guimaraes@exemplo.com",
            Senha = senha
        };

        var erros = Validar(request);

        Assert.Contains(erros, e => e.MemberNames.Contains(nameof(request.Senha)));
    }

    [Fact]
    public void CadastroRequest_ComSenhaDe8Caracteres_DeveSerValido()
    {
        var request = new CadastroProfissionalRequestDTO
        {
            Nome = "Sonia Guimaraes",
            Email = "sonia.guimaraes@exemplo.com",
            Senha = "12345678"
        };

        Assert.Empty(Validar(request));
    }

    // ---------- Login ----------

    [Fact]
    public async Task LoginAsync_ComCredenciaisCorretas_DeveRetornarTokenJwtValido()
    {
        const string senha = "MinhaSenha@123";
        var profissional = CriarProfissional(id: 7, senha);

        _repoMock
            .Setup(r => r.BuscarPorEmailAsync(profissional.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profissional);

        var resposta = await _service.LoginAsync(new LoginRequestDTO
        {
            Email = profissional.Email,
            Senha = senha
        });

        Assert.Equal(7, resposta.ProfissionalId);
        Assert.True(resposta.ExpiraEm > DateTime.UtcNow.AddMinutes(58));
        Assert.True(resposta.ExpiraEm <= DateTime.UtcNow.AddMinutes(61));

        var validacao = await new Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler()
            .ValidateTokenAsync(resposta.Token, ParametrosDeValidacao());

        Assert.True(validacao.IsValid, validacao.Exception?.Message);
        Assert.Equal("7", validacao.ClaimsIdentity.FindFirst(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub)?.Value);
        Assert.Equal(profissional.Email, validacao.ClaimsIdentity.FindFirst(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Email)?.Value);
    }

    [Fact]
    public async Task LoginAsync_ComEmailInexistente_DeveLancarCredenciaisInvalidasException()
    {
        _repoMock
            .Setup(r => r.BuscarPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Profissional?)null);

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            _service.LoginAsync(new LoginRequestDTO
            {
                Email = "naoexiste@exemplo.com",
                Senha = "QualquerSenha1"
            }));
    }

    [Fact]
    public async Task LoginAsync_ComSenhaIncorreta_DeveLancarCredenciaisInvalidasException()
    {
        var profissional = CriarProfissional(id: 7, senha: "SenhaCorreta@123");

        _repoMock
            .Setup(r => r.BuscarPorEmailAsync(profissional.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profissional);

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            _service.LoginAsync(new LoginRequestDTO
            {
                Email = profissional.Email,
                Senha = "SenhaErrada@123"
            }));
    }

    [Fact]
    public async Task LoginAsync_ComEmailInexistenteOuSenhaIncorreta_DeveRetornarMesmaMensagemDeErro()
    {
        var profissional = CriarProfissional(id: 7, senha: "SenhaCorreta@123");

        _repoMock
            .Setup(r => r.BuscarPorEmailAsync(profissional.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profissional);
        _repoMock
            .Setup(r => r.BuscarPorEmailAsync("naoexiste@exemplo.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Profissional?)null);

        var porSenha = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            _service.LoginAsync(new LoginRequestDTO { Email = profissional.Email, Senha = "SenhaErrada@123" }));

        var porEmail = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            _service.LoginAsync(new LoginRequestDTO { Email = "naoexiste@exemplo.com", Senha = "SenhaErrada@123" }));

        // Nada que revele qual dos dois campos falhou
        Assert.Equal(porSenha.Message, porEmail.Message);
    }

    private static Profissional CriarProfissional(int id, string senha) => new()
    {
        ProfissionalId = id,
        Nome = "Sonia Guimaraes",
        Email = "sonia.guimaraes@exemplo.com",
        SenhaHash = BCrypt.Net.BCrypt.EnhancedHashPassword(senha)
    };

private static List<System.ComponentModel.DataAnnotations.ValidationResult> Validar(object model)
  {
    var resultados = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
    System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
        model,
        new System.ComponentModel.DataAnnotations.ValidationContext(model),
        resultados,
        validateAllProperties: true);
    return resultados;
  }

private static Microsoft.IdentityModel.Tokens.TokenValidationParameters ParametrosDeValidacao() => new()
  {
    ValidateIssuer = true,
    ValidIssuer = Jwt.Issuer,
    ValidateAudience = true,
    ValidAudience = Jwt.Audience,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(Jwt.Key)),
    ClockSkew = TimeSpan.Zero
  };
}