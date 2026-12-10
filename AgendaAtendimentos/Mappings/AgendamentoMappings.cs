using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class AgendamentoMappings
{
    public static AgendamentoResponse ToAgendamentoResponse(this Agendamento agendamento)
    {
        return new AgendamentoResponse
        {
            AgendamentoId = agendamento.AgendamentoId,
            ClienteId = agendamento.ClienteId,
            NomeCliente = agendamento.Cliente?.NomeCliente ?? string.Empty,
            ServicoId = agendamento.ServicoId,
            NomeServico = agendamento.Servico?.NomeServico ?? string.Empty,
            HorarioInicio = agendamento.HorarioInicio,
            HorarioFim = agendamento.HorarioFim,
            ValorAtendimento = agendamento.ValorAtendimento,
            StatusAgendamento = agendamento.StatusAgendamento,
            StatusDescricao = agendamento.StatusAgendamento.ToDescricao()
        };
    }
}