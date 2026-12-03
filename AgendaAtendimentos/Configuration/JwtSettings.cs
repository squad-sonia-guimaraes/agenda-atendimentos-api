using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.Configuration;

public class JwtSettings
{
    public const string Secao = "Jwt";

    [Required, MinLength(32, ErrorMessage = "A chave JWT deve ter no mínimo 32 caracteres.")]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpiracaoMinutos { get; set; } = 60;
}