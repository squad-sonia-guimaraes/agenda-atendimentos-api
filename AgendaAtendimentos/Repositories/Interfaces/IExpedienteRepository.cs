using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces
{
    public interface IExpedienteRepository
    {
        Task<Expediente> CriarExpediente(Expediente expediente);
        Task<Expediente?> ObterPorId(int id);
        Task<IEnumerable<Expediente>> ObterPorProfissionalId(int profissionalId);
        Task<Expediente> AtualizarExpediente(Expediente expediente);
        Task<bool> ExisteExpedienteNoDia(int profissionalId, DayOfWeek diaSemana, int? ignorarExpedienteId = null);
        Task RemoverExpediente(Expediente expediente);
    }
}
