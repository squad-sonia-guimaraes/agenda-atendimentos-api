using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.DTOs.Expediente
{
    public class RequestCriarExpediente
    {
        [DefaultValue(1)]
        [Range(1, int.MaxValue, ErrorMessage = "Informe um ProfissionalId válido.")]
        public int ProfissionalId { get; set; }

        // 0 = Domingo, 1 = Segunda, 2 = Terça, 3 = Quarta, 4 = Quinta, 5 = Sexta, 6 = Sábado
        public DayOfWeek DiaSemana { get; set; }

        [DefaultValue("08:00")]
        [Required(ErrorMessage = "A hora de início é obrigatória.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Use o formato HH:mm (ex.: 08:00).")]
        public string HoraInicio { get; set; } = string.Empty;

        [DefaultValue("17:00")]
        [Required(ErrorMessage = "A hora de fim é obrigatória.")]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Use o formato HH:mm (ex.: 18:00).")]
        public string HoraFim { get; set; } = string.Empty;
    }
}
