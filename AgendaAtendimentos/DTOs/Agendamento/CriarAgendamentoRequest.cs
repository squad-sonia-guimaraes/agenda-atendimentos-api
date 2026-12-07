using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.DTOs.Agendamento;

/// <summary>
/// Dados para marcar um novo atendimento.
/// </summary>
public class CriarAgendamentoRequest
{
    /// <summary>
    /// Identificador do cliente que será atendido.
    /// </summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Informe um cliente válido.")]
    public int ClienteId { get; set; }

    /// <summary>
    /// Identificador do serviço que será realizado.
    /// </summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Informe um serviço válido.")]
    public int ServicoId { get; set; }

    /// <summary>
    /// Data e horário de início no formato ISO 8601, sem fuso horário.
    /// </summary>
    /// <example>2026-11-03T10:00:00</example>
    [Required(ErrorMessage = "O horário de início é obrigatório.")]
    public DateTime? HorarioInicio { get; set; }
}