using System.Security.Claims;
using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<IActionResult> Listar()
    {
        return Executar(async () =>
        {
            var profissionalId = ObterProfissionalId();
            var clientes = await _service.ListarTodosAsync(profissionalId);

            return Ok(clientes);
        });
    }

    [HttpGet("{id:int}")]
    public Task<IActionResult> Buscar(int id)
    {
        return Executar(async () =>
        {
            var profissionalId = ObterProfissionalId();
            var cliente = await _service.BuscarPorIdAsync(id, profissionalId);

            return Ok(cliente);
        });
    }

    [HttpPost]
    public Task<IActionResult> Cadastrar([FromBody] CriarClienteRequest request)
    {
        return Executar(async () =>
        {
            var profissionalId = ObterProfissionalId();

            var cliente = await _service.CadastrarAsync(
                request, profissionalId);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = cliente.ClienteId },
                cliente);
        });
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Atualizar(
        int id,
        [FromBody] AtualizarClienteRequest request)
    {
        return Executar(async () =>
        {
            var profissionalId = ObterProfissionalId();

            var cliente = await _service.AtualizarAsync(
                id, request, profissionalId);

            return Ok(cliente);
        });
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Excluir(int id)
    {
        return Executar(async () =>
        {
            var profissionalId = ObterProfissionalId();

            await _service.ExcluirAsync(id, profissionalId);

            return NoContent();
        });
    }

    private int ObterProfissionalId()
    {
        // TODO: Revisar após Dev 1.
        // Confirmar que JWT usa ClaimTypes.NameIdentifier e que ProfissionalId é int
        var identificador = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(identificador, out var profissionalId))
            throw new UnauthorizedAccessException(
                "Profissional não autenticada.");

        return profissionalId;
    }

    private async Task<IActionResult> Executar(
    Func<Task<IActionResult>> acao)
    {
        try
        {
            return await acao();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { Mensagem = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Mensagem = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Mensagem = ex.Message });
        }
        catch (NotSupportedException ex)
        {
            return StatusCode(501, new { Mensagem = ex.Message });
        }
    }
}