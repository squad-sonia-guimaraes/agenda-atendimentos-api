using System.Globalization;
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
        private readonly IAgendamentoRepository _agendamentoRepository;
        private readonly TimeProvider _timeProvider;

        public ExpedienteService(
            IExpedienteRepository expedienteRepository,
            IUsuariaLogadaService usuarioLogadoService,
            IAgendamentoRepository agendamentoRepository,
            TimeProvider timeProvider)
        {
            _expedienteRepository = expedienteRepository;
            _usuarioLogadoService = usuarioLogadoService;
            _agendamentoRepository = agendamentoRepository;
            _timeProvider = timeProvider;
        }

        public async Task<ResponseExpediente> CriarExpediente(RequestCriarExpediente request)
        {
            var profissionalIdLogado = _usuarioLogadoService.ObterProfissionalId();

            if (request.DiaSemana is not { } diaSemana)
                throw new ArgumentException(
                    "O dia da semana é obrigatório.",
                    nameof(RequestCriarExpediente.DiaSemana));

            ValidarDiaSemana(diaSemana);

            var horaInicio = ConverterHorario(request.HoraInicio, nameof(request.HoraInicio));
            var horaFim = ConverterHorario(request.HoraFim, nameof(request.HoraFim));
            await ValidarExpediente(profissionalIdLogado, diaSemana, horaInicio, horaFim);

            var expediente = new Expediente
            {
                ProfissionalId = profissionalIdLogado,
                DiaSemana = diaSemana,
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

            var horaInicio = ConverterHorario(request.HoraInicio, nameof(request.HoraInicio));
            var horaFim = ConverterHorario(request.HoraFim, nameof(request.HoraFim));
            ValidarIntervalo(horaInicio, horaFim);

            var foraDoNovoHorario = await ExistemAgendamentosFuturosAfetados(
                profissionalIdLogado,
                existente.DiaSemana,
                horaInicio,
                horaFim);

            if (foraDoNovoHorario)
                throw new InvalidOperationException(
                    "Existem agendamentos futuros neste dia fora do novo horário. Remarque ou cancele esses agendamentos antes.");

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

            var possuiAgendamentos = await ExistemAgendamentosFuturosAfetados(
                profissionalIdLogado,
                expediente.DiaSemana);

            if (possuiAgendamentos)
                throw new InvalidOperationException(
                    "Existem agendamentos futuros neste dia da semana. Remarque ou cancele esses agendamentos antes de remover o expediente.");

            await _expedienteRepository.RemoverExpediente(expediente);
            return true;
        }

        // Sem novo horário (remoção): qualquer agendamento futuro no dia é afetado
        private async Task<bool> ExistemAgendamentosFuturosAfetados(
            int profissionalId,
            DayOfWeek diaSemana,
            TimeOnly? novaHoraInicio = null,
            TimeOnly? novaHoraFim = null)
        {
            var agora = _timeProvider.GetLocalNow().DateTime;

            var pendentes = await _agendamentoRepository.ListarPendentesAPartirDeAsync(
                agora,
                profissionalId);

            return pendentes
                .Where(a => a.HorarioInicio.DayOfWeek == diaSemana)
                .Any(a =>
                    novaHoraInicio is null ||
                    novaHoraFim is null ||
                    TimeOnly.FromDateTime(a.HorarioInicio) < novaHoraInicio ||
                    TimeOnly.FromDateTime(a.HorarioFim) > novaHoraFim);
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
            TimeOnly horaFim)
        {
            ValidarIntervalo(horaInicio, horaFim);

            var jaExisteNoDia = await _expedienteRepository.ExisteExpedienteNoDia(
                profissionalId,
                diaSemana);

            if (jaExisteNoDia)
                throw new ArgumentException(
                    "Já existe um expediente cadastrado para este dia da semana.",
                    nameof(RequestCriarExpediente.DiaSemana));
        }

        private static void ValidarDiaSemana(DayOfWeek diaSemana)
        {
            if (diaSemana < DayOfWeek.Sunday || diaSemana > DayOfWeek.Saturday)
                throw new ArgumentException(
                    "O dia da semana deve ser um valor entre 0 (Domingo) e 6 (Sábado).",
                    nameof(RequestCriarExpediente.DiaSemana));
        }

        private static void ValidarIntervalo(TimeOnly horaInicio, TimeOnly horaFim)
        {
            if (horaInicio >= horaFim)
                throw new ArgumentException(
                    "A hora de início deve ser anterior à hora de fim.",
                    nameof(RequestCriarExpediente.HoraInicio));
        }

        private static TimeOnly ConverterHorario(string horario, string nomeCampo)
        {
            if (!TimeOnly.TryParseExact(
                    horario,
                    "HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var resultado))
            {
                throw new ArgumentException(
                    "O horário deve estar no formato HH:mm.",
                    nomeCampo);
            }

            return resultado;
        }
    }
}