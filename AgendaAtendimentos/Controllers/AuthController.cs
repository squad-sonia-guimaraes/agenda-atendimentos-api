using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgendaAtendimentos.DTOs.Auth;
using AgendaAtendimentos.Services.Exceptions;
using AgendaAtendimentos.Services.Interfaces;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(IAuthService authService) : ControllerBase
{

    [HttpPost("cadastro")]
    [ProducesResponseType(typeof(AuthResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CadastroProfissionalRequestDTO request, CancellationToken ct)
    {
        try
        {
            var resposta = await authService.CadastrarAsync(request, ct);
            return StatusCode(StatusCodes.Status201Created, resposta);
        }
        catch (EmailJaCadastradoException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Cadastro não realizado.",
                detail: ex.Message);
        }
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDTO request, CancellationToken ct)
    {
        try
        {
            var resposta = await authService.LoginAsync(request, ct);
            return Ok(resposta);
        }
        catch (CredenciaisInvalidasException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Falha na autenticação.",
                detail: ex.Message);
        }
    }
}