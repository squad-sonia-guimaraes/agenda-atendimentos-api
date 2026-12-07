using AgendaAtendimentos.DTOs.Agendamento;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IAgendamentoService
{
    Task<AgendamentoResponse> CriarAsync(
        CriarAgendamentoRequest request,
        int profissionalId);

    Task<AgendamentoResponse> BuscarPorIdAsync(
        int agendamentoId,
        int profissionalId);

    Task<List<AgendamentoResponse>> ListarAgendaDoDiaAsync(
        DateOnly data,
        int profissionalId);
}