using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Repositories.Interfaces
{
    public interface IExpedienteRepository
    {
        Task<Expediente> CriarExpediente(Expediente expediente);
    }
}
