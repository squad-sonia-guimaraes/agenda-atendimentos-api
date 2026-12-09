using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services
{
    public class ExpedienteService : IExpedienteService
    {
        private readonly IExpedienteRepository _expedienteRepository;
        private readonly IUsuariaLogadaService _usuarioLogadoService;

        public ExpedienteService(
            IExpedienteRepository expedienteRepository,
            IUsuariaLogadaService usuarioLogadoService)
        {
            _expedienteRepository = expedienteRepository;
            _usuarioLogadoService = usuarioLogadoService;
        }

        public async Task<ResponseExpediente> CriarExpediente(RequestCriarExpediente request)
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();
            var horaInicio = TimeOnly.ParseExact(request.HoraInicio, "HH:mm");
            var horaFim = TimeOnly.ParseExact(request.HoraFim, "HH:mm");

            if (request.DiaSemana < DayOfWeek.Sunday || request.DiaSemana > DayOfWeek.Saturday)
                throw new ArgumentException("O dia da semana deve ser um valor entre 0 (Domingo) e 6 (Sábado).");

            await ValidarExpediente(profissionalIdLogado, request.DiaSemana, horaInicio, horaFim);

            var expediente = new Expediente
            {
                ProfissionalId = profissionalIdLogado,
                DiaSemana = request.DiaSemana,
                HoraInicio = horaInicio,
                HoraFim = horaFim
            };

            var criado = await _expedienteRepository.CriarExpediente(expediente);

            return MapearParaResponse(criado);
        }

        public async Task<IEnumerable<ResponseExpediente>> ObterExpedientes()
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            var expedientes = await _expedienteRepository.ObterPorProfissionalId(profissionalIdLogado);

            return expedientes.Select(MapearParaResponse);
        }

        public async Task<ResponseExpediente?> AtualizarExpediente(int id, RequestAtualizarExpediente request)
        {

            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            var existente = await _expedienteRepository.ObterPorId(id, profissionalIdLogado);
            if (existente is null)
                return null;

            var horaInicio = TimeOnly.ParseExact(request.HoraInicio, "HH:mm");
            var horaFim = TimeOnly.ParseExact(request.HoraFim, "HH:mm");

            if (horaInicio >= horaFim)
                throw new ArgumentException("A hora de início deve ser anterior à hora de fim.");

            existente.HoraInicio = horaInicio;
            existente.HoraFim = horaFim;

            var atualizado = await _expedienteRepository.AtualizarExpediente(existente);

            return MapearParaResponse(atualizado);
        }

        public async Task<bool> RemoverExpediente(int id)
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            var expediente = await _expedienteRepository.ObterPorId(id, profissionalIdLogado);
            if (expediente is null)
                return false;

            await _expedienteRepository.RemoverExpediente(expediente);
            return true;
        }

        private static ResponseExpediente MapearParaResponse(Expediente expediente) => new()
        {
            Id = expediente.Id,
            ProfissionalId = expediente.ProfissionalId,
            DiaSemana = expediente.DiaSemana,
            DiaSemanaDescricao = FormatarDiaSemana(expediente.DiaSemana),
            HoraInicio = expediente.HoraInicio.ToString("HH:mm"),
            HoraFim = expediente.HoraFim.ToString("HH:mm")
        };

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

        private async Task ValidarExpediente(
            int profissionalId,
            DayOfWeek diaSemana,
            TimeOnly horaInicio,
            TimeOnly horaFim,
            int? ignorarExpedienteId = null)
        {
            if (horaInicio >= horaFim)
                throw new ArgumentException("A hora de início deve ser anterior à hora de fim.");

            var jaExisteNoDia = await _expedienteRepository.ExisteExpedienteNoDia(
                profissionalId,
                diaSemana,
                ignorarExpedienteId);

            if (jaExisteNoDia)
                throw new ArgumentException("Já existe um expediente cadastrado para este dia da semana.");
        }
    }
}