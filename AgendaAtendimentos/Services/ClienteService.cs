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
        var cliente = new Cliente
        {
            ProfissionalId = profissionalId,
            NomeCliente = NormalizarNome(request.NomeCliente),
            Telefone = request.Telefone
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

        cliente.NomeCliente = NormalizarNome(request.NomeCliente);
        cliente.Telefone = request.Telefone;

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

        // Impede a exclusão de clientes com agendamentos vinculados.
        var possuiAgendamentos =
            await _agendamentoRepository.ClientePossuiAgendamentosAsync(
                clienteId,
                profissionalId);

        if (possuiAgendamentos)
        {
            throw new InvalidOperationException(
                "Não é permitido excluir um cliente com agendamentos vinculados.");
        }

        _clienteRepository.Excluir(cliente);

        await _clienteRepository.SalvarAsync();

        return true;
    }

    private static string NormalizarNome(string nomeCliente)
    {
        var nome = nomeCliente.Trim();

        if (nome.Length < 2)
        {
            throw new ArgumentException(
                "O nome do cliente deve ter entre 2 e 100 caracteres.",
                nameof(CriarClienteRequest.NomeCliente));
        }

        return nome;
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