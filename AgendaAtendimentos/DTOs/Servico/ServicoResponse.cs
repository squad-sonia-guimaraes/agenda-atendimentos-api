namespace AgendaAtendimentos.DTOs.Servico;

/// <summary>
/// Representação de um serviço retornado pela API.
/// </summary>
public class ServicoResponse
{
    // a identificação da profissional já é obtida pelo JWT

    /// <summary>
    /// Identificador único do serviço.
    /// </summary>
    /// <example>1</example>
    public int ServicoId { get; set; }

    /// <summary>
    /// Nome do serviço oferecido.
    /// </summary>
    /// <example>Limpeza de Pele</example>
    public string NomeServico { get; set; } = string.Empty;

    /// <summary>
    /// Duração do serviço em minutos.
    /// </summary>
    /// <example>60</example>
    public int DuracaoMinutos { get; set; }

    /// <summary>
    /// Preço do serviço em reais.
    /// </summary>
    /// <example>120.00</example>
    public decimal Preco { get; set; }
}