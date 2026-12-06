using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Models;

namespace AgendaAtendimentos.Mappings;

public static class ServicoMappings
{
    public static ServicoResponse ToResponse(this Servico servico)
    {
        return new ServicoResponse
        {
            ServicoId = servico.ServicoId,
            NomeServico = servico.NomeServico,
            DuracaoMinutos = servico.DuracaoMinutos,
            Preco = servico.Preco
        };
    }
}