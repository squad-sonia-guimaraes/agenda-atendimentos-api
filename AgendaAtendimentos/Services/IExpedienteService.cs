using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Services
{
    public interface IExpedienteService
    {
        Task<ResponseCriarExpediente> CriarExpediente(RequestCriarExpediente request);
    }
}
