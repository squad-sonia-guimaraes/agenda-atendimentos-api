using AgendaAtendimentos.DTOs.Faturamento;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IFaturamentoService
{
    /// <summary>
    /// Consolida o valor total do faturamento e a quantidade de atendimentos concluídos
    /// de uma profissional em um mês/ano.
    /// </summary>

    Task<FaturamentoMensalResponse> ConsultarFaturamentoMensalAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default);
}