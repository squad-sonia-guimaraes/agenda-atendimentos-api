namespace AgendaAtendimentos.DTOs.Servico;

public class ServicoResponse
{
    // a identificação da profissional já é obtida pelo JWT
    public int ServicoId { get; set; }

    public string NomeServico { get; set; } = string.Empty;

    public int DuracaoMinutos { get; set; }

    public decimal Preco { get; set; }
}