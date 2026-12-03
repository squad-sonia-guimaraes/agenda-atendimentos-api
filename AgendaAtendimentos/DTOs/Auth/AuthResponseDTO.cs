namespace AgendaAtendimentos.DTOs.Auth;

public record AuthResponseDTO(
    int ProfissionalId,
    string Nome,
    string Email,
    string Token,
    DateTime ExpiraEm);