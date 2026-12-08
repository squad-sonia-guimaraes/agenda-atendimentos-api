namespace AgendaAtendimentos.DTOs.Faturamento;

/// <summary>Resumo do faturamento mensal da profissional.</summary>
public class FaturamentoMensalResponse
{
    /// <summary>Mês de referência (1 a 12).</summary>
    public int Mes { get; set; }

    /// <summary>Ano de referência.</summary>
    public int Ano { get; set; }

    /// <summary>Soma do preço cobrado dos atendimentos concluídos no mês.</summary>
    public decimal ValorTotal { get; set; }

    /// <summary>Quantidade de atendimentos concluídos no mês.</summary>
    public int QuantidadeAtendimentosConcluidos { get; set; }
} 