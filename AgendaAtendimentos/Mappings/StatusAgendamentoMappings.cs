using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class StatusAgendamentoMappings
{
    public static string ToDescricao(this StatusAgendamento status) => status switch
    {
        StatusAgendamento.Agendado => "Agendado",
        StatusAgendamento.Concluido => "Concluído",
        StatusAgendamento.Cancelado => "Cancelado",
        StatusAgendamento.Faltou => "Faltou",
        _ => status.ToString()
    };

    public static StatusAgendamentoResponse ToResponse(
        this Agendamento agendamento)
    {
        return new StatusAgendamentoResponse
        {
            AgendamentoId = agendamento.AgendamentoId,
            StatusAgendamento = agendamento.StatusAgendamento,
            StatusDescricao = agendamento.StatusAgendamento.ToDescricao()
        };
    }
}