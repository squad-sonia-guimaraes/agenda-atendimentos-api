using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.DTOs;

public class AtualizarStatusAgendamentoRequest
{
    [Required(ErrorMessage = "O status do agendamento é uma informação obrigatória")]
    [EnumDataType(typeof(StatusAgendamento),
        ErrorMessage = "O status de agendamento informado é inválido")]
    public StatusAgendamento? StatusAgendamento { get; set; }
}
