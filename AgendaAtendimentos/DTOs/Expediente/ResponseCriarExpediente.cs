namespace AgendaAtendimentos.DTOs.Expediente
{
    public class ResponseCriarExpediente
    {
        public int Id { get; set; }
        public int ProfissionalId { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFim { get; set; }
    }
}