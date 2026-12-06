using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/servicos")]
public class ServicosController : ControllerBase
{
    private readonly IServicoService _service;

    public ServicosController(IServicoService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<IActionResult> Listar()
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            var servicos = await _service.ListarTodosAsync(profissionalId);

            return Ok(servicos);
        });
    }

    [HttpGet("{id:int}")]
    public Task<IActionResult> Buscar(int id)
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.BuscarPorIdAsync(
                id, profissionalId);

            return Ok(servico);
        });
    }

    [HttpPost]
    public Task<IActionResult> Cadastrar(
        [FromBody] CriarServicoRequest request)
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.CadastrarAsync(
                request, profissionalId);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = servico.ServicoId },
                servico);
        });
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Atualizar(
        int id,
        [FromBody] AtualizarServicoRequest request)
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.AtualizarAsync(
                id, request, profissionalId);

            return Ok(servico);
        });
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Excluir(int id)
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            await _service.ExcluirAsync(id, profissionalId);

            return NoContent();
        });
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