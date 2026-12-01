namespace AgendaAtendimentos.DTOs.Expediente
{
    public class RequestCriarExpediente
    {
        public int ProfissionalId { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFim { get; set; }

        public RequestCriarExpediente(){}

        public RequestCriarExpediente(int id, int profissionalId, DayOfWeek diaSemana, TimeOnly horaInicio, TimeOnly horaFim)
        {
            ProfissionalId = profissionalId;
            DiaSemana = diaSemana;
            HoraInicio = horaInicio;
            HoraFim = horaFim;
        }
    }
}
