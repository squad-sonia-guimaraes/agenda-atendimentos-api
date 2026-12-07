using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class StatusAgendamentoMappings
{
    public static StatusAgendamentoResponse ToResponse(
        this Agendamento agendamento)
    {
        return new StatusAgendamentoResponse
        {
            AgendamentoId = agendamento.AgendamentoId,
            StatusAgendamento = agendamento.StatusAgendamento
        };
    }
}