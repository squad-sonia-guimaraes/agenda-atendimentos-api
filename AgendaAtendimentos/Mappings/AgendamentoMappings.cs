using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Enums;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class AgendamentoMappings
{
    // Nome diferente de ToResponse para nao quberar com o mapping de status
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
            StatusDescricao = DescreverStatus(agendamento.StatusAgendamento)
        };
    }

    private static string DescreverStatus(StatusAgendamento status) => status switch
    {
        StatusAgendamento.Agendado => "Agendado",
        StatusAgendamento.Concluido => "Concluído",
        StatusAgendamento.Cancelado => "Cancelado",
        StatusAgendamento.Faltou => "Faltou",
        _ => status.ToString()
    };
}