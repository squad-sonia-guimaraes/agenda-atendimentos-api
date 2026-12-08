namespace AgendaAtendimentos.DTOs.Faturamento;

/// <summary>
/// Dados para validar faturamento mensal.
/// </summary>
public record FaturamentoMensalResponse(
    int Mes,
    int Ano,
    decimal ValorTotal,
    int QuantidadeAtendimentosConcluidos);