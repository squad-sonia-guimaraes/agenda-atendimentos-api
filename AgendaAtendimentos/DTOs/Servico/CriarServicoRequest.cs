using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.Validations;

namespace AgendaAtendimentos.DTOs.Servico;

/// <summary>
/// Dados para cadastro de um novo serviço no catálogo da profissional.
/// </summary>
public class CriarServicoRequest
{
    /// <summary>
    /// Nome do serviço oferecido (entre 2 e 100 caracteres).
    /// </summary>
    /// <example>Limpeza de Pele</example>
    [Required(ErrorMessage = "O nome do serviço é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
    [ComprimentoSemEspacos(2, 100, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
    public string NomeServico { get; set; } = string.Empty;

    /// <summary>
    /// Duração do atendimento em minutos (mínimo 5 e múltiplo de 5).
    /// </summary>
    /// <example>60</example>
    [DefaultValue(60)]
    [Range(5, int.MaxValue, ErrorMessage = "A duração de um atendimento deve ser de pelo menos 5 minutos")]
    [MultiploDe(5, ErrorMessage = "A duração de um atendimento deve ser em intervalos de 5 minutos (múltiplo de 5)")]
    public int DuracaoMinutos { get; set; }

    /// <summary>
    /// Preço cobrado pelo serviço (não negativo).
    /// </summary>
    /// <example>120.00</example>
    [DefaultValue(50)]
    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "O preço não pode ser negativo")]
    public decimal Preco { get; set; }
}
