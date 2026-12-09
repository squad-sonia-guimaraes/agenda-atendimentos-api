using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.DTOs;

public class StatusAgendamentoResponse
{
    public int AgendamentoId { get; set; }

    public StatusAgendamento StatusAgendamento { get; set; }

    public string StatusDescricao { get; set; } = string.Empty;
}
