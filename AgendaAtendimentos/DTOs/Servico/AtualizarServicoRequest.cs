using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AgendaAtendimentos.DTOs.Servico;

public class AtualizarServicoRequest
{
    [Required(ErrorMessage = "O nome do serviço é um item obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
    public string NomeServico { get; set; } = string.Empty;

    [DefaultValue(60)]
    [Range(5, int.MaxValue, ErrorMessage = "A duração de um atendimento deve ser de pelo menos 5 minutos")]
    public int DuracaoMinutos { get; set; }

    [DefaultValue(50)]
    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "O preço não pode ser negativo")]
    public decimal Preco { get; set; }
}
