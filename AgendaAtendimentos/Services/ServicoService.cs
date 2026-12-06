using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Mappings;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class ServicoService : IServicoService
{
    private readonly IServicoRepository _repository;

    public ServicoService(IServicoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServicoResponse> CadastrarAsync(
        CriarServicoRequest request,
        int profissionalId)
    {
        ValidarServico(
            request.NomeServico,
            request.DuracaoMinutos,
            request.Preco);

        var servico = new Servico
        {
            ProfissionalId = profissionalId,
            NomeServico = request.NomeServico.Trim(),
            DuracaoMinutos = request.DuracaoMinutos,
            Preco = request.Preco
        };

        await _repository.CadastrarAsync(servico);
        await _repository.SalvarAsync();

        return servico.ToResponse();
    }

    public async Task<List<ServicoResponse>> ListarTodosAsync(
        int profissionalId)
    {
        var servicos = await _repository.ListarTodosAsync(profissionalId);

        return servicos.Select(s => s.ToResponse()).ToList();
    }

    public async Task<ServicoResponse> BuscarPorIdAsync(
        int servicoId,
        int profissionalId)
    {
        var servico = await BuscarServicoAsync(servicoId, profissionalId);

        return servico.ToResponse();
    }

    public async Task<ServicoResponse> AtualizarAsync(
        int servicoId,
        AtualizarServicoRequest request,
        int profissionalId)
    {
        ValidarServico(
            request.NomeServico,
            request.DuracaoMinutos,
            request.Preco);

        var servico = await BuscarServicoAsync(servicoId, profissionalId);

        servico.NomeServico = request.NomeServico.Trim();
        servico.DuracaoMinutos = request.DuracaoMinutos;
        servico.Preco = request.Preco;

        _repository.Atualizar(servico);
        await _repository.SalvarAsync();

        return servico.ToResponse();
    }

    public async Task ExcluirAsync(int servicoId, int profissionalId)
    {
        // var servico = await BuscarServicoAsync(servicoId, profissionalId);

        // TODO:  Confirmar a assinatura de ServicoPossuiAgendamentosAsync no IAgendamentoRepository + bloquear a exclusão quando houver agendamentos
        /*
        var possuiAgendamentos =
            await _agendamentoRepository.ServicoPossuiAgendamentosAsync(
                servicoId,
                profissionalId);

        if (possuiAgendamentos) throw new InvalidOperationException("Não é permitido excluir um serviço com agendamentos vinculados.");
        */

        // _repository.Excluir(servico);
        // await _repository.SalvarAsync();

        throw new NotSupportedException("A exclusão de serviços depende da integração com Agendamentos");
    }


    private async Task<Servico> BuscarServicoAsync(
        int servicoId,
        int profissionalId)
    {
        var servico = await _repository.BuscarPorIdAsync(
            servicoId, profissionalId);

        if (servico == null) throw new KeyNotFoundException("Serviço não encontrado");

        return servico;
    }

    private static void ValidarServico(
        string nomeServico,
        int duracaoMinutos,
        decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nomeServico) ||
            nomeServico.Trim().Length < 2 ||
            nomeServico.Trim().Length > 100)
        {
            throw new ArgumentException("O nome do serviço deve ter entre 2 e 100 caracteres");
        }

        if (duracaoMinutos < 5)
            throw new ArgumentException("A duração de um atendimento deve ser de pelo menos 5 minutos");

        if (preco < 0) throw new ArgumentException("O preço não pode ser negativo");

    }
}