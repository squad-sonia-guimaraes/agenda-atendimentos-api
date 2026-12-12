using AgendaAtendimentos.DTOs;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgendaAtendimentos.Extensions;

namespace AgendaAtendimentos.Controllers;

[ApiController]
[Authorize]
[Route("api/clientes")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista os clientes da profissional autenticada.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ClienteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listar()
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var clientes = await _service.ListarTodosAsync(profissionalId);

            return Ok(clientes);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
    }

    /// <summary>
    /// Busca um cliente da profissional autenticada.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Buscar(int id)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var cliente = await _service.BuscarPorIdAsync(id, profissionalId);

            return Ok(cliente);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Cliente não encontrado.",
                detail: ex.Message);
        }
    }

    /// <summary>
    /// Cadastra um cliente para a profissional autenticada.
    /// </summary>
    /// <response code="409">Já existe um cliente com o mesmo nome e telefone.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar([FromBody] CriarClienteRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var cliente = await _service.CadastrarAsync(
                request, profissionalId);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = cliente.ClienteId },
                cliente);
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
            return RespostaClienteDuplicado(ex);
        }
    }

    /// <summary>
    /// Atualiza os dados de um cliente da profissional autenticada.
    /// </summary>
    /// <response code="409">Já existe outro cliente com o mesmo nome e telefone.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(
        int id,
        [FromBody] AtualizarClienteRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var cliente = await _service.AtualizarAsync(
                id, request, profissionalId);

            return Ok(cliente);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Cliente não encontrado.",
                detail: ex.Message);
        }
        catch (ArgumentException ex)
        {
            return RespostaValidacao(ex);
        }
        catch (InvalidOperationException ex)
        {
            return RespostaClienteDuplicado(ex);
        }
    }

    /// <summary>
    /// Exclui (inativa) um cliente sem agendamentos pendentes. O histórico de agendamentos é mantido.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            await _service.ExcluirAsync(id, profissionalId);

            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Cliente não encontrado.",
                detail: ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Exclusão não permitida.",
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

    private IActionResult RespostaClienteDuplicado(
        InvalidOperationException ex)
    {
        return Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Cliente já cadastrado.",
            detail: ex.Message);
    }

    private IActionResult RespostaValidacao(ArgumentException ex)
    {
        var campo = string.IsNullOrWhiteSpace(ex.ParamName)
            ? string.Empty
            : ex.ParamName;

        ModelState.AddModelError(campo, ex.MensagemSemParametro());

        return ValidationProblem(ModelState);
    }
}