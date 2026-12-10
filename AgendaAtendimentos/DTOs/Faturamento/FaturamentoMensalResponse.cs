namespace AgendaAtendimentos.DTOs.Faturamento;

/// <summary>
/// Resumo do faturamento mensal da profissional.
/// </summary>
public class FaturamentoMensalResponse
{
    /// <summary>
    /// Mês de referência (1 a 12).
    /// </summary>
    /// <example>11</example>
    public int Mes { get; set; }

    /// <summary>
    /// Ano de referência.
    /// </summary>
    /// <example>2026</example>
    public int Ano { get; set; }

    /// <summary>
    /// Soma do preço cobrado dos atendimentos concluídos no mês.
    /// </summary>
    /// <example>280.00</example>
    public decimal ValorTotal { get; set; }

    /// <summary>
    /// Quantidade de atendimentos concluídos no mês.
    /// </summary>
    /// <example>3</example>
    public int QuantidadeAtendimentosConcluidos { get; set; }
}