using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Services.Interface
{
    public interface IExpedienteService
    {
        Task<ResponseExpediente> CriarExpediente(RequestCriarExpediente request);
        Task<IEnumerable<ResponseExpediente>> ObterPorProfissionalId(int profissionalId);
        Task<ResponseExpediente?> AtualizarExpediente(int id, RequestAtualizarExpediente request);
        Task<bool> RemoverExpediente(int id);
    }
}
