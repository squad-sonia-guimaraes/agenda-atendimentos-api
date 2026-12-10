using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.Validations;

namespace AgendaAtendimentos.Models;

public class Servico
{
    [Key]
    public int ServicoId { get; set; }

    public int ProfissionalId { get; set; }

    public Profissional Profissional { get; set; } = null!;

    [Required(ErrorMessage = "O nome do serviço é um item obrigatório")]
    [StringLength(100, MinimumLength = 2)]
    [ComprimentoSemEspacos(2, 100, ErrorMessage = "O nome do serviço deve ter entre 2 e 100 caracteres")]
    public string NomeServico { get; set; } = string.Empty;

    [Range(5, int.MaxValue,
        ErrorMessage = "A duração de um atendimento deve ser de pelo menos 5 minutos")]
    [MultiploDe(5, ErrorMessage = "A duração de um atendimento deve ser em intervalos de 5 minutos")]
    public int DuracaoMinutos { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335",
        ErrorMessage = "O preço não pode ser negativo")]
    public decimal Preco { get; set; }

    // false = serviço excluído, mas mantém o histórico de agendamentos
    public bool Ativo { get; set; } = true;

    // Agendamentos vinculados ao cliente
    public List<Agendamento> Agendamentos { get; set; } = new();
}