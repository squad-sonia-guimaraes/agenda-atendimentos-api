using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;

namespace AgendaAtendimentos.Services
{
    public class ExpedienteService : IExpedienteService
    {
        private readonly IExpedienteRepository _expedienteRepository;

        public ExpedienteService(IExpedienteRepository expedienteRepository)
        {
            _expedienteRepository = expedienteRepository;
        }

        public async Task<Expediente> CriarExpediente(RequestCriarExpediente request)
        {
            if (request.HoraInicio >= request.HoraFim)
            {
                throw new ArgumentException("A hora de início deve ser anterior à hora de fim.");
            }
            var expediente = new Expediente
            {
                ProfissionalId = request.ProfissionalId,
                DiaSemana = request.DiaSemana,
                HoraInicio = request.HoraInicio,
                HoraFim = request.HoraFim
            };

            return await _expedienteRepository.CriarExpediente(expediente);
        }
    }
}
