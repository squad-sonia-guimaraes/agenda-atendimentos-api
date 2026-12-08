using AgendaAtendimentos.DTOs.Faturamento;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IFaturamentoService
{
    /// <summary>
    /// Consolida o valor total do faturamento e a quantidade de atendimentos concluídos
    /// de uma profissional em um mês/ano.
    /// </summary>
    /// <exception cref="Exceptions.ValidacaoException">Mês ou ano inválidos (HTTP 400).</exception>
    Task<FaturamentoMensalResponse> ConsultarFaturamentoMensalAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default);
}