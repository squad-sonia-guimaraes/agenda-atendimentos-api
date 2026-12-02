using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.DTOs.Expediente
{
    public class RequestAtualizarExpediente
    {
        [Required(ErrorMessage = "A hora de início é obrigatória.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Use o formato HH:mm (ex.: 08:00).")]
        public string HoraInicio { get; set; } = string.Empty;

        [Required(ErrorMessage = "A hora de fim é obrigatória.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Use o formato HH:mm (ex.: 18:00).")]
        public string HoraFim { get; set; } = string.Empty;
    }
}