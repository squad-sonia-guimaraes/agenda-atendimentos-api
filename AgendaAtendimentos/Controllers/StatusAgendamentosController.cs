using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/agendamentos")]
public class StatusAgendamentosController : ControllerBase
{
    private readonly IStatusAgendamentoService _service;

    public StatusAgendamentosController(IStatusAgendamentoService service)
    {
        _service = service;
    }

    [HttpPut("{id:int}/status")]
    public Task<IActionResult> AtualizarStatus(
        int id,
        [FromBody] AtualizarStatusAgendamentoRequest request)
    {
        return Executar(async () =>
        {
            // TODO: Revisar após Dev 1. Confirmar namespace, assinatura e tratamento de erros
            // do método ObterProfissionalId().

            var profissionalId = User.ObterProfissionalId();

            var agendamento = await _service.AtualizarStatusAsync(
                id,
                request,
                profissionalId);

            return Ok(agendamento);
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
    }
}