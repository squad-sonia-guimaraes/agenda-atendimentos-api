using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Mappings;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class ServicoService : IServicoService
{
    private readonly IServicoRepository _repository;
    private readonly IAgendamentoRepository _agendamentoRepository;

    public ServicoService(
        IServicoRepository repository,
        IAgendamentoRepository agendamentoRepository)
    {
        _repository = repository;
        _agendamentoRepository = agendamentoRepository;
    }

    public async Task<ServicoResponse> CadastrarAsync(
        CriarServicoRequest request,
        int profissionalId)
    {
        var nomeServico = NormalizarNome(request.NomeServico);

        ValidarServico(
            nomeServico,
            request.DuracaoMinutos,
            request.Preco);

        await ValidarDuplicidadeAsync(
            nomeServico, request.DuracaoMinutos, request.Preco, profissionalId);

        var servico = new Servico
        {
            ProfissionalId = profissionalId,
            NomeServico = nomeServico,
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
        var nomeServico = NormalizarNome(request.NomeServico);

        ValidarServico(
            nomeServico,
            request.DuracaoMinutos,
            request.Preco);

        var servico = await BuscarServicoAsync(servicoId, profissionalId);

        await ValidarDuplicidadeAsync(
            nomeServico, request.DuracaoMinutos, request.Preco, profissionalId, servicoId);

        servico.NomeServico = nomeServico;
        servico.DuracaoMinutos = request.DuracaoMinutos;
        servico.Preco = request.Preco;

        _repository.Atualizar(servico);
        await _repository.SalvarAsync();

        return servico.ToResponse();
    }

    public async Task ExcluirAsync(int servicoId, int profissionalId)
    {
        var servico = await BuscarServicoAsync(servicoId, profissionalId);

        // Só bloqueia se houver agendamento pendente (status Agendado).
        var possuiAgendamentosPendentes =
            await _agendamentoRepository.ServicoPossuiAgendamentosPendentesAsync(
                servicoId,
                profissionalId);

        if (possuiAgendamentosPendentes)
        {
            throw new InvalidOperationException(
                "Não é permitido excluir um serviço com agendamentos pendentes. " +
                "Conclua ou cancele esses agendamentos antes.");
        }

        // preserva o histórico de agendamentos e o faturamento
        servico.Ativo = false;

        _repository.Atualizar(servico);
        await _repository.SalvarAsync();
    }

    private async Task ValidarDuplicidadeAsync(
        string nomeServico,
        int duracaoMinutos,
        decimal preco,
        int profissionalId,
        int? ignorarServicoId = null)
    {
        var duplicado = await _repository.ExisteServicoDuplicadoAsync(
            nomeServico,
            duracaoMinutos,
            preco,
            profissionalId,
            ignorarServicoId);

        if (duplicado)
        {
            throw new InvalidOperationException(
                "Já existe um serviço cadastrado com este nome, duração e preço.");
        }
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

    private static string NormalizarNome(string nomeServico)
    {
        if (string.IsNullOrWhiteSpace(nomeServico))
        {
            throw new ArgumentException(
                "O nome do serviço é obrigatório.",
                nameof(CriarServicoRequest.NomeServico));
        }

        return string.Join(
            " ",
            nomeServico.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static void ValidarServico(
        string nomeServico,
        int duracaoMinutos,
        decimal preco)
    {
        if (nomeServico.Length is < 2 or > 100)
        {
            throw new ArgumentException(
                "O nome do serviço deve ter entre 2 e 100 caracteres",
                nameof(CriarServicoRequest.NomeServico));
        }

        if (duracaoMinutos < 5 || duracaoMinutos % 5 != 0)
        {
            throw new ArgumentException(
                "A duração de um atendimento deve ser de pelo menos 5 minutos e múltipla de 5 minutos",
                nameof(CriarServicoRequest.DuracaoMinutos));
        }

        if (preco < 0)
        {
            throw new ArgumentException(
                "O preço não pode ser negativo",
                nameof(CriarServicoRequest.Preco));
        }
    }
}