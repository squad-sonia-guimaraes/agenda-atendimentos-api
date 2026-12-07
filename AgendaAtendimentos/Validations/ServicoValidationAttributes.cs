using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.Validations;

/// <summary>
/// Valida se um valor inteiro é múltiplo do divisor configurado.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class MultiploDeAttribute : ValidationAttribute
{
    public int Divisor { get; }

    public MultiploDeAttribute(int divisor)
    {
        if (divisor <= 0)
            throw new ArgumentOutOfRangeException(nameof(divisor), "O divisor deve ser positivo.");

        Divisor = divisor;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is int numero && numero % Divisor != 0)
        {
            var mensagem = ErrorMessage ?? $"O campo {validationContext.DisplayName} deve ser múltiplo de {Divisor}.";
            return new ValidationResult(mensagem, [validationContext.MemberName ?? validationContext.DisplayName]);
        }

        return ValidationResult.Success;
    }
}

/// <summary>
/// Valida o comprimento da string após remover espaços nas extremidades,
/// impedindo valores compostos apenas por espaços em branco.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class ComprimentoSemEspacosAttribute : ValidationAttribute
{
    public int Minimo { get; }
    public int Maximo { get; }

    public ComprimentoSemEspacosAttribute(int minimo, int maximo)
    {
        Minimo = minimo;
        Maximo = maximo;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        if (value is string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return ValidationResult.Success;

            var tamanho = texto.Trim().Length;
            if (tamanho < Minimo || tamanho > Maximo)
            {
                var mensagem = ErrorMessage ??
                    $"O campo {validationContext.DisplayName} deve ter entre {Minimo} e {Maximo} caracteres.";
                return new ValidationResult(mensagem, [validationContext.MemberName ?? validationContext.DisplayName]);
            }
        }

        return ValidationResult.Success;
    }
}
