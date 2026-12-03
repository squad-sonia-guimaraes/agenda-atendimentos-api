namespace AgendaAtendimentos.Models;

public class Profissional
{
    public int ProfissionalId { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    // TODO: Revisar o vínculo na integração com Clientes.
    // public List<Cliente> Clientes { get; set; } = new();
}