using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/agendamentos")]
[Produces("application/json")]
public class StatusAgendamentosController : ControllerBase
{
    private readonly IStatusAgendamentoService _service;

    public StatusAgendamentosController(IStatusAgendamentoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Atualiza o status de um agendamento da profissional autenticada
    /// </summary>
    /// <param name="id">
    /// Identificador do agendamento que terá o status atualizado
    /// </param>
    /// <param name="request">
    /// Informe o novo status no Request body:
    /// 2 = Concluido, 3 = Cancelado, 4 = Faltou.
    /// O valor 1 (Agendado) não é permitido como novo status
    /// </param>
    /// <response code="200">Status atualizado com sucesso.</response>
    /// <response code="400">Status informado é inválido</response>
    /// <response code="401">Usuário não autenticado</response>
    /// <response code="404">Agendamento não encontrado</response>
    /// <response code="409">Transição de status não permitida</response>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(StatusAgendamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AtualizarStatus(
        int id,
        [FromBody] AtualizarStatusAgendamentoRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var agendamento = await _service.AtualizarStatusAsync(
                id,
                request,
                profissionalId);

            return Ok(agendamento);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Não autorizado.",
                detail: ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Agendamento não encontrado.",
                detail: ex.Message);
        }
        catch (ArgumentException ex)
        {
            var campo = string.IsNullOrWhiteSpace(ex.ParamName)
                ? nameof(AtualizarStatusAgendamentoRequest.StatusAgendamento)
                : ex.ParamName;

            ModelState.AddModelError(campo, ex.MensagemSemParametro());

            return ValidationProblem(ModelState);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Transição de status não permitida.",
                detail: ex.Message);
        }
    }
}