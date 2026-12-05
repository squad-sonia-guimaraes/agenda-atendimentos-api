using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interface;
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

        public async Task<IEnumerable<ResponseExpediente>> ObterPorProfissionalId(int profissionalId)
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            if (profissionalId != profissionalIdLogado)
                throw new UnauthorizedAccessException("Você não tem permissão para visualizar os expedientes de outra profissional.");

            var expedientes = await _expedienteRepository.ObterPorProfissionalId(profissionalId);

            return expedientes.Select(MapearParaResponse);
        }

        public async Task<ResponseExpediente?> AtualizarExpediente(int id, RequestAtualizarExpediente request)
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            var existente = await _expedienteRepository.ObterPorId(id);
            if (existente is null)
                return null;

            if (existente.ProfissionalId != profissionalIdLogado)
                throw new UnauthorizedAccessException("Você não tem permissão para alterar este expediente.");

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

            var expediente = await _expedienteRepository.ObterPorId(id);
            if (expediente is null)
                return false;

            if (expediente.ProfissionalId != profissionalIdLogado)
                throw new UnauthorizedAccessException("Você não tem permissão para remover este expediente.");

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