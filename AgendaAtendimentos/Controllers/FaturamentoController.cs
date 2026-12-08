using AgendaAtendimentos.DTOs.Faturamento;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/faturamento")]
[Produces("application/json")]
public class FaturamentoController : ControllerBase
{
    private readonly IFaturamentoService _faturamentoService;

    public FaturamentoController(IFaturamentoService faturamentoService)
    {
        _faturamentoService = faturamentoService;
    }

    /// <summary>
    /// Consulta o faturamento mensal da profissional autenticada.
    /// </summary>

    [HttpGet("mensal")]
    [ProducesResponseType(typeof(FaturamentoMensalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ConsultarMensal(
        [FromQuery] int mes,
        [FromQuery] int ano,
        CancellationToken cancellationToken)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();
            if (profissionalId == 0)
                return Unauthorized();

            var resultado = await _faturamentoService
                .ConsultarFaturamentoMensalAsync(profissionalId, mes, ano, cancellationToken);

            return Ok(resultado);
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

        ModelState.AddModelError(campo, ex.Message);

        return ValidationProblem(ModelState);
    }
}