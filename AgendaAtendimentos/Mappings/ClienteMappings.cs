using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class ClienteMappings
{
    public static ClienteResponse ToResponse(this Cliente cliente)
    {
        return new ClienteResponse
        {
            ClienteId = cliente.ClienteId,
            NomeCliente = cliente.NomeCliente,
            Telefone = cliente.Telefone
        };
    }
}