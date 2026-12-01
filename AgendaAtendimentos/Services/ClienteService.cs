using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Models;
using AgendaAtendimentos.Repositories.Interfaces;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<ClienteResponse> CadastrarAsync(
        CriarClienteRequest request,
        int profissionalId)
    {
        var cliente = new Cliente
        {
            ProfissionalId = profissionalId,
            NomeCliente = request.NomeCliente,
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

        cliente.NomeCliente = request.NomeCliente;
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

        if (cliente == null) throw new KeyNotFoundException($"Cliente {clienteId} não encontrado.");

        // TODO: Integrar ClientePossuiAgendamentosAsync antes de habilitar a exclusão de clientes.
        throw new NotSupportedException("A exclusão de clientes ainda não está disponível.");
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