namespace AgendaAtendimentos.DTOs.Expediente
{
    public class ResponseCriarExpediente
    {
        public int Id { get; set; }
        public int ProfissionalId { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public string DiaSemanaDescricao { get; set; } = string.Empty;
        public String HoraInicio { get; set; } = string.Empty;
        public String HoraFim { get; set; } = string.Empty;
    }
}