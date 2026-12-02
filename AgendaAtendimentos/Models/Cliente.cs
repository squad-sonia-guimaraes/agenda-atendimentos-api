namespace AgendaAtendimentos.Models;

public class Cliente
{
    public int ClienteId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int ProfissionalId { get; set; }
    public Profissional Profissional { get; set; } = null!;
}