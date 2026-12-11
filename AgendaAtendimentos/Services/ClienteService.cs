using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IAgendamentoRepository _agendamentoRepository;

    public ClienteService(
        IClienteRepository clienteRepository,
        IAgendamentoRepository agendamentoRepository)
    {
        _clienteRepository = clienteRepository;
        _agendamentoRepository = agendamentoRepository;
    }

    public async Task<ClienteResponse> CadastrarAsync(
        CriarClienteRequest request,
        int profissionalId)
    {
        var nomeCliente = NormalizarNome(request.NomeCliente);
        var telefone = NormalizarTelefone(request.Telefone);

        await ValidarDuplicidadeAsync(nomeCliente, telefone, profissionalId);

        var cliente = new Cliente
        {
            ProfissionalId = profissionalId,
            NomeCliente = nomeCliente,
            Telefone = telefone
        };

        await _clienteRepository.CadastrarAsync(cliente);
        await _clienteRepository.SalvarAsync();

        return ConverterParaResponse(cliente);
    }

    public async Task<List<ClienteResponse>> ListarTodosAsync(
        int profissionalId)
    {
        var clientes = await _clienteRepository.ListarTodosAsync(profissionalId);

        return clientes
            .Select(cliente => ConverterParaResponse(cliente))
            .ToList();
    }

    public async Task<ClienteResponse> BuscarPorIdAsync(
        int clienteId,
        int profissionalId)
    {
        var cliente = await _clienteRepository.BuscarPorIdAsync(
            clienteId,
            profissionalId);

        if (cliente == null) throw new KeyNotFoundException($"Cliente {clienteId} não encontrado.");

        return ConverterParaResponse(cliente);
    }

    public async Task<ClienteResponse> AtualizarAsync(
        int clienteId,
        AtualizarClienteRequest request,
        int profissionalId)
    {
        var cliente = await _clienteRepository.BuscarPorIdAsync(
            clienteId,
            profissionalId);

        if (cliente == null) throw new KeyNotFoundException($"Cliente {clienteId} não encontrado.");

        var nomeCliente = NormalizarNome(request.NomeCliente);
        var telefone = NormalizarTelefone(request.Telefone);

        await ValidarDuplicidadeAsync(nomeCliente, telefone, profissionalId, clienteId);

        cliente.NomeCliente = nomeCliente;
        cliente.Telefone = telefone;

        _clienteRepository.Atualizar(cliente);
        await _clienteRepository.SalvarAsync();

        return ConverterParaResponse(cliente);
    }

    public async Task<bool> ExcluirAsync(
    int clienteId,
    int profissionalId)
    {
        var cliente = await _clienteRepository.BuscarPorIdAsync(
            clienteId,
            profissionalId);

        if (cliente is null)
        {
            throw new KeyNotFoundException(
                $"Cliente {clienteId} não encontrado.");
        }

        // Só bloqueia se houver agendamento pendente (status Agendado).
        var possuiAgendamentosPendentes =
            await _agendamentoRepository.ClientePossuiAgendamentosPendentesAsync(
                clienteId,
                profissionalId);

        if (possuiAgendamentosPendentes)
        {
            throw new InvalidOperationException(
                "Não é permitido excluir um cliente com agendamentos pendentes. " +
                "Conclua ou cancele esses agendamentos antes.");
        }

        // Exclusão lógica: preserva o histórico de agendamentos e o faturamento.
        cliente.Ativo = false;

        _clienteRepository.Atualizar(cliente);

        await _clienteRepository.SalvarAsync();

        return true;
    }

    private async Task ValidarDuplicidadeAsync(
        string nomeCliente,
        string telefone,
        int profissionalId,
        int? ignorarClienteId = null)
    {
        var duplicado = await _clienteRepository.ExisteClienteDuplicadoAsync(
            nomeCliente,
            telefone,
            profissionalId,
            ignorarClienteId);

        if (duplicado)
        {
            throw new InvalidOperationException(
                "Já existe um cliente cadastrado com este nome e telefone.");
        }
    }

    private static string NormalizarNome(string nomeCliente)
    {
        if (string.IsNullOrWhiteSpace(nomeCliente))
        {
            throw new ArgumentException(
                "O nome do cliente é obrigatório.",
                nameof(CriarClienteRequest.NomeCliente));
        }

        var nome = string.Join(
            " ",
            nomeCliente.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (nome.Length is < 2 or > 100)
        {
            throw new ArgumentException(
                "O nome do cliente deve ter entre 2 e 100 caracteres.",
                nameof(CriarClienteRequest.NomeCliente));
        }

        return nome;
    }

    private static string NormalizarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
        {
            throw new ArgumentException(
                "O telefone é obrigatório.",
                nameof(CriarClienteRequest.Telefone));
        }

        var digitos = new string(telefone.Where(c => c is >= '0' and <= '9').ToArray());

        if (digitos.Length is < 10 or > 11)
        {
            throw new ArgumentException(
                "Informe um telefone com DDD e 10 ou 11 dígitos.",
                nameof(CriarClienteRequest.Telefone));
        }

        return digitos;
    }

    private static ClienteResponse ConverterParaResponse(Cliente cliente)
    {
        return new ClienteResponse
        {
            ClienteId = cliente.ClienteId,
            NomeCliente = cliente.NomeCliente,
            Telefone = cliente.Telefone
        };
    }
}