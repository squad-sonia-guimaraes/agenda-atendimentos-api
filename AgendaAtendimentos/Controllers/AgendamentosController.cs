using System.ComponentModel.DataAnnotations;
using AgendaAtendimentos.DTOs.Agendamento;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

/// <summary>
/// Marcação de atendimentos e agenda do dia da profissional autenticada.
/// </summary>
[ApiController]
[Authorize]
[Route("api/agendamentos")]
[Produces("application/json")]
public class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoService _service;

    public AgendamentosController(IAgendamentoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Marca um novo atendimento para a profissional autenticada.
    /// </summary>
    /// <param name="request">Cliente, serviço e horário de início do atendimento.</param>
    /// <response code="201">Agendamento criado com sucesso.</response>
    /// <response code="400">Dados inválidos, horário com fuso, cliente ou serviço não encontrado, ou horário fora do expediente.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="409">Já existe um agendamento que se sobrepõe a esse horário.</response>
    [HttpPost]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CriarAgendamentoRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var agendamento = await _service.CriarAsync(request, profissionalId);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = agendamento.AgendamentoId },
                agendamento);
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
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Horário indisponível.",
                detail: ex.Message);
        }
    }

    /// <summary>
    /// Busca um agendamento da profissional autenticada.
    /// </summary>
    /// <param name="id">Identificador do agendamento.</param>
    /// <response code="200">Agendamento encontrado.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Agendamento não encontrado para a profissional autenticada.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Buscar(int id)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var agendamento = await _service.BuscarPorIdAsync(id, profissionalId);

            return Ok(agendamento);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Agendamento não encontrado.",
                detail: ex.Message);
        }
    }

    /// <summary>
    /// Lista a agenda de uma data, em ordem de horário.
    /// </summary>
    /// <param name="data">Data da agenda no formato ISO 8601 (AAAA-MM-DD).</param>
    /// <response code="200">Agenda da data (lista vazia se não houver agendamentos).</response>
    /// <response code="400">Data ausente ou em formato inválido.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<AgendamentoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AgendaDoDia(
        [FromQuery, Required(ErrorMessage = "Informe a data no formato AAAA-MM-DD.")] DateOnly? data)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var agenda = await _service.ListarAgendaDoDiaAsync(data!.Value, profissionalId);

            return Ok(agenda);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);

        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Agendamento não encontrado.",
                detail: ex.Message);
        }
        catch (ArgumentException ex) when (!string.IsNullOrWhiteSpace(ex.ParamName))
        {
            // 400 apontando o campo, no mesmo formato da validacao automatica
            var mensagem = ex.Message.Replace($" (Parameter '{ex.ParamName}')", string.Empty);
            ModelState.AddModelError(ex.ParamName, mensagem);
            return ValidationProblem(ModelState);
        }
        catch (ArgumentException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Dados inválidos.",
                detail: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Horário indisponível.",
                detail: ex.Message);
        }
    }

    private IActionResult RespostaNaoAutorizada(
        UnauthorizedAccessException ex)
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

        var mensagem = ex.Message.Split(Environment.NewLine)[0];

        ModelState.AddModelError(campo, mensagem);

        return ValidationProblem(ModelState);
    }
}