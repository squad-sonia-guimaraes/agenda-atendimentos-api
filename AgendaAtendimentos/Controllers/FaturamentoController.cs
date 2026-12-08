using System.Security.Claims;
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FaturamentoMensalResponse>> ConsultarMensal(
        [FromQuery] int mes,
        [FromQuery] int ano,
        CancellationToken cancellationToken)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claim, out var profissionalId))
            return Unauthorized();

        var resultado = await _faturamentoService
            .ConsultarFaturamentoMensalAsync(profissionalId, mes, ano, cancellationToken);

        return Ok(resultado);
    }
}