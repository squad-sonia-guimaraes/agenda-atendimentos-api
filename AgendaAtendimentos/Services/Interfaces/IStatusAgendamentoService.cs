using AgendaAtendimentos.Enums;

namespace AgendaAtendimentos.Services.Interfaces;

public interface IStatusAgendamentoService
{
    void ValidarTransicaoStatus(
        StatusAgendamento statusAtual,
        StatusAgendamento novoStatus);
}