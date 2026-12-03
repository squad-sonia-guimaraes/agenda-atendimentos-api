using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.Models;

public class Agendamento
{
    // Construtor exigido pelo EF Core
    private Agendamento() { }

    public int AgendamentoId { get; private set; }

    public int ProfissionalId { get; private set; }
    public Profissional Profissional { get; private set; } = null!;

    public int ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;

    public int ServicoId { get; private set; }
    public Servico Servico { get; private set; } = null!;

    /// <summary>Início do atendimento, sempre em UTC (serializa em ISO 8601, ex.: 2026-12-10T14:00:00Z).</summary>
    public DateTime DataHoraInicio { get; private set; }

    /// <summary>Calculado na criação (início + duração do serviço). Imutável.</summary>
    public DateTime DataHoraFim { get; private set; }

    /// <summary>Copiado do serviço na criação. Imutável, mesmo que o preço do serviço mude depois.</summary>
    public decimal PrecoCobrado { get; private set; }

    public StatusAgendamento Status { get; private set; }

    public static Agendamento Criar(
        int profissionalId, int clienteId, Servico servico, DateTime dataHoraInicioUtc)
    {
        ArgumentNullException.ThrowIfNull(servico);

        if (dataHoraInicioUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("A data de início deve estar em UTC.", nameof(dataHoraInicioUtc));

        if (servico.ProfissionalId != profissionalId)
            throw new ArgumentException("O serviço não pertence à profissional informada.", nameof(servico));

        if (servico.DuracaoMinutos <= 0)
            throw new ArgumentException("O serviço deve ter duração maior que zero.", nameof(servico));

        return new Agendamento
        {
            ProfissionalId = profissionalId,
            ClienteId = clienteId,
            ServicoId = servico.ServicoId,
            DataHoraInicio = dataHoraInicioUtc,
            DataHoraFim = dataHoraInicioUtc.AddMinutes(servico.DuracaoMinutos),
            PrecoCobrado = servico.Preco,
            Status = StatusAgendamento.Agendado
        };
    }

    public void Concluir() => AlterarStatus(StatusAgendamento.Concluido);
    public void Cancelar() => AlterarStatus(StatusAgendamento.Cancelado);
    public void MarcarFalta() => AlterarStatus(StatusAgendamento.Faltou);

    // Só um agendamento "Agendado" pode mudar de status
    private void AlterarStatus(StatusAgendamento novo)
    {
        if (Status != StatusAgendamento.Agendado)
            throw new InvalidOperationException($"Não é possível alterar um agendamento com status {Status}.");

        Status = novo;
    }
}