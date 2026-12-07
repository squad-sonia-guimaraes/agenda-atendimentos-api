using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.DTOs.Agendamento;

/// <summary>
/// Representação de um agendamento retornado pela API.
/// </summary>
public class AgendamentoResponse
{
    /// <summary>
    /// Identificador do agendamento.
    /// </summary>
    /// <example>1</example>
    public int AgendamentoId { get; set; }

    /// <summary>
    /// Identificador do cliente atendido.
    /// </summary>
    /// <example>1</example>
    public int ClienteId { get; set; }

    /// <summary>
    /// Nome do cliente atendido.
    /// </summary>
    /// <example>Maria Silva</example>
    public string NomeCliente { get; set; } = string.Empty;

    /// <summary>
    /// Identificador do serviço realizado.
    /// </summary>
    /// <example>1</example>
    public int ServicoId { get; set; }

    /// <summary>
    /// Nome do serviço realizado.
    /// </summary>
    /// <example>Manicure</example>
    public string NomeServico { get; set; } = string.Empty;

    /// <summary>
    /// Data e horário de início do atendimento.
    /// </summary>
    /// <example>2026-11-03T10:00:00</example>
    public DateTime HorarioInicio { get; set; }

    /// <summary>
    /// Data e horário de fim, calculado na criação (início + duração do serviço).
    /// </summary>
    /// <example>2026-11-03T10:45:00</example>
    public DateTime HorarioFim { get; set; }

    /// <summary>
    /// Preço do serviço copiado no momento da criação do agendamento.
    /// </summary>
    /// <example>80.00</example>
    public decimal ValorAtendimento { get; set; }

    /// <summary>
    /// Status do agendamento (1 = Agendado, 2 = Concluido, 3 = Cancelado, 4 = Faltou).
    /// </summary>
    /// <example>1</example>
    public StatusAgendamento StatusAgendamento { get; set; }

    /// <summary>
    /// Nome do status, para facilitar a leitura.
    /// </summary>
    /// <example>Agendado</example>
    public string StatusDescricao { get; set; } = string.Empty;
}