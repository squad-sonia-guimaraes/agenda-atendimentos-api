using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

/// <summary>
/// Gerenciamento dos expedientes de atendimento da profissional autenticada.
/// </summary>
[ApiController]
[Authorize]
[Route("api/expedientes")]
[Produces("application/json")]
public class ExpedientesController : ControllerBase
{
    private readonly IExpedienteService _expedienteService;

    public ExpedientesController(IExpedienteService expedienteService)
    {
        _expedienteService = expedienteService;
    }

    /// <summary>
    /// Cadastra um novo expediente para a profissional autenticada.
    /// </summary>
    /// <param name="request">Dados do expediente a ser cadastrado.</param>
    /// <response code="201">Expediente cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos, apontando o(s) campo(s) com erro.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CriarExpediente([FromBody] RequestCriarExpediente request)
    {
        try
        {
            var resultado = await _expedienteService.CriarExpediente(request);
            return StatusCode(StatusCodes.Status201Created, resultado);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (ArgumentException ex)
        {
            return RespostaValidacao(ex);
        }
    }

    /// <summary>
    /// Lista todos os expedientes da profissional autenticada.
    /// </summary>
    /// <response code="200">Lista de expedientes retornada com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ResponseExpediente>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar()
    {
        try
        {
            var expedientes = await _expedienteService.ObterExpedientes();
            return Ok(expedientes);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
    }

    /// <summary>
    /// Atualiza um expediente da profissional autenticada.
    /// </summary>
    /// <param name="id">Identificador do expediente a ser atualizado.</param>
    /// <param name="request">Novos horários do expediente.</param>
    /// <response code="200">Expediente atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos, apontando o(s) campo(s) com erro.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Expediente não encontrado para a profissional autenticada.</response>
    /// <response code="409">Existem agendamentos futuros fora do novo horário.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] RequestAtualizarExpediente request)
    {
        try
        {
            var atualizado = await _expedienteService.AtualizarExpediente(id, request);
            if (atualizado is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Expediente não encontrado.",
                    detail: $"Expediente {id} não encontrado.");
            }

            return Ok(atualizado);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (ArgumentException ex)
        {
            return RespostaValidacao(ex);
        }
        catch (InvalidOperationException ex)
        {
            return RespostaAgendamentosAfetados(ex);
        }
    }

    /// <summary>
    /// Deleta um expediente da profissional autenticada.
    /// </summary>
    /// <param name="id">Identificador do expediente a ser excluído.</param>
    /// <response code="204">Expediente excluído com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Expediente não encontrado para a profissional autenticada.</response>
    /// <response code="409">Existem agendamentos futuros neste dia da semana.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            var removido = await _expedienteService.RemoverExpediente(id);
            if (!removido)
            {
                return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Expediente não encontrado.",
                    detail: $"Expediente {id} não encontrado.");
            }

            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (InvalidOperationException ex)
        {
            return RespostaAgendamentosAfetados(ex);
        }
    }

    private IActionResult RespostaAgendamentosAfetados(InvalidOperationException ex)
    {
        return Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Expediente possui agendamentos futuros.",
            detail: ex.Message);
    }

    private IActionResult RespostaNaoAutorizada(UnauthorizedAccessException ex)
    {
        return Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: "Não autorizado.",
            detail: ex.Message);
    }

    private IActionResult RespostaValidacao(ArgumentException ex)
    {
        var campo = string.IsNullOrWhiteSpace(ex.ParamName)
            ? string.Empty
            : ex.ParamName;

        var mensagem = ex.MensagemSemParametro();

        ModelState.AddModelError(campo, mensagem);

        return ValidationProblem(ModelState);
    }
}