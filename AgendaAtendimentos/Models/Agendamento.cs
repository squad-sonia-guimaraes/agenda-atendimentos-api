using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.Models;

public class Agendamento
{
    [Key]
    public int AgendamentoId { get; set; }

    public int ProfissionalId { get; set; }

    public Profissional Profissional { get; set; } = null!;

    public int ClienteId { get; set; }

    public Cliente Cliente { get; set; } = null!;

    public int ServicoId { get; set; }

    public Servico Servico { get; set; } = null!;

    [Required]
    public DateTime HorarioInicio { get; set; }

    [Required]
    public DateTime HorarioFim { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "O preço do atendimento não pode ser negativo")]
    public decimal ValorAtendimento { get; set; }

    public StatusAgendamento StatusAgendamento { get; set; } = StatusAgendamento.Agendado;
}