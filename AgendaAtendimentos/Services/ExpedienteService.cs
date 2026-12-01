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

        public async Task<ResponseCriarExpediente> CriarExpediente(RequestCriarExpediente request)
        {
            var horaInicio = TimeOnly.ParseExact(request.HoraInicio, "HH:mm");
            var horaFim = TimeOnly.ParseExact(request.HoraFim, "HH:mm");

            if (horaInicio >= horaFim)
            {
                throw new ArgumentException("A hora de início deve ser anterior à hora de fim.");
            }

            var expediente = new Expediente
            {
                ProfissionalId = request.ProfissionalId,
                DiaSemana = request.DiaSemana,
                HoraInicio = horaInicio,
                HoraFim = horaFim
            };

            var criado = await _expedienteRepository.CriarExpediente(expediente);

            return new ResponseCriarExpediente
            {
                Id = criado.Id,
                ProfissionalId = criado.ProfissionalId,
                DiaSemana = criado.DiaSemana,
                DiaSemanaDescricao = FormatarDiaSemana(criado.DiaSemana),
                HoraInicio = criado.HoraInicio.ToString("HH:mm"),
                HoraFim = criado.HoraFim.ToString("HH:mm")
            };
        }
        private static string FormatarDiaSemana(DayOfWeek diaSemana) => diaSemana switch
        {
            DayOfWeek.Sunday => "Domingo",
            DayOfWeek.Monday => "Segunda-feira",
            DayOfWeek.Tuesday => "Terça-feira",
            DayOfWeek.Wednesday => "Quarta-feira",
            DayOfWeek.Thursday => "Quinta-feira",
            DayOfWeek.Friday => "Sexta-feira",
            DayOfWeek.Saturday => "Sábado",
            _ => diaSemana.ToString()
        };
    }
}
