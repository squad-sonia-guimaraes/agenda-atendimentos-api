using AgendaAtendimentos.DTOs.Faturamento;
using AgendaAtendimentos.Exceptions;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class FaturamentoService(IAgendamentoRepository agendamentoRepository) : IFaturamentoService
{
    private const int AnoMinimo = 2000;

    public async Task<FaturamentoMensalResponse> ConsultarFaturamentoMensalAsync(
        int profissionalId,
        int mes,
        int ano,
        CancellationToken cancellationToken = default)
    {
        Validar(mes, ano);

        var agendamentos = await agendamentoRepository
            .ListarConcluidosPorMesAsync(profissionalId, mes, ano, cancellationToken);

        var concluidos = agendamentos
            .Where(a => a.Status == StatusAgendamento.Concluido)
            .ToList();

        var valorTotal = concluidos.Sum(a => a.PrecoCobrado);

        return new FaturamentoMensalResponse(
            Mes: mes,
            Ano: ano,
            ValorTotal: valorTotal,
            QuantidadeAtendimentosConcluidos: concluidos.Count);
    }

    private static void Validar(int mes, int ano)
    {
        if (mes is < 1 or > 12)
            throw new ValidacaoException("O mês deve estar entre 1 e 12.");

        var anoMaximo = DateTime.UtcNow.Year + 1;

        if (ano < AnoMinimo || ano > anoMaximo)
            throw new ValidacaoException($"O ano deve estar entre {AnoMinimo} e {anoMaximo}.");
    }
}