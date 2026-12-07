using AgendaAtendimentos.DTOs.Expediente;

namespace AgendaAtendimentos.Services.Interfaces
{
    public interface IExpedienteService
    {
        Task<ResponseExpediente> CriarExpediente(RequestCriarExpediente request);
        Task<IEnumerable<ResponseExpediente>> ObterExpedientes();
        Task<ResponseExpediente?> AtualizarExpediente(int id, RequestAtualizarExpediente request);
        Task<bool> RemoverExpediente(int id);
    }
}