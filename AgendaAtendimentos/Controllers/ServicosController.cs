using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

/// <summary>
/// Gerenciamento do catálogo de serviços oferecidos pela profissional autenticada.
/// </summary>
[ApiController]
[Authorize]
[Route("api/servicos")]
[Produces("application/json")]
public class ServicosController : ControllerBase
{
    private readonly IServicoService _service;

    public ServicosController(IServicoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todos os serviços cadastrados pela profissional autenticada.
    /// </summary>
    /// <response code="200">Lista de serviços da profissional retornada com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<ServicoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public Task<IActionResult> Listar()
    {
        return Executar(async () =>
        {
            var profissionalId = User.ObterProfissionalId();

            var servicos = await _service.ListarTodosAsync(profissionalId);

            return Ok(servicos);
        });
    }

    /// <summary>
    /// Busca um serviço específico pertencente à profissional autenticada.
    /// </summary>
    /// <param name="id">Identificador do serviço.</param>
    /// <response code="200">Serviço encontrado e retornado com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Serviço não encontrado para a profissional autenticada.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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

    /// <summary>
    /// Cadastra um novo serviço para a profissional autenticada.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    ///
    ///     POST /api/servicos
    ///     {
    ///       "nomeServico": "Limpeza de Pele",
    ///       "duracaoMinutos": 60,
    ///       "preco": 120.00
    ///     }
    ///
    /// Regras de validação:
    /// - `nomeServico`: entre 2 e 100 caracteres.
    /// - `duracaoMinutos`: mínimo 5 minutos e múltiplo de 5.
    /// - `preco`: valor maior ou igual a 0.
    /// </remarks>
    /// <param name="request">Dados do serviço a ser cadastrado.</param>
    /// <response code="201">Serviço cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos, apontando o(s) campo(s) com erro.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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

    /// <summary>
    /// Atualiza os dados de um serviço existente da profissional autenticada.
    /// </summary>
    /// <remarks>
    /// Exemplo de requisição:
    ///
    ///     PUT /api/servicos/1
    ///     {
    ///       "nomeServico": "Limpeza de Pele Profunda",
    ///       "duracaoMinutos": 90,
    ///       "preco": 150.00
    ///     }
    /// </remarks>
    /// <param name="id">Identificador do serviço a ser atualizado.</param>
    /// <param name="request">Novos dados do serviço.</param>
    /// <response code="200">Serviço atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos, apontando o(s) campo(s) com erro.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Serviço não encontrado para a profissional autenticada.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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

    /// <summary>
    /// Exclui um serviço da profissional autenticada caso não possua agendamentos vinculados.
    /// </summary>
    /// <param name="id">Identificador do serviço a ser excluído.</param>
    /// <response code="204">Serviço excluído com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Serviço não encontrado para a profissional autenticada.</response>
    /// <response code="409">Não é permitido excluir um serviço que possui agendamentos vinculados.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
            if (!string.IsNullOrWhiteSpace(ex.ParamName))
            {
                var mensagemLimpa = ex.Message.Split(Environment.NewLine)[0];
                ModelState.AddModelError(ex.ParamName, mensagemLimpa);
                return ValidationProblem(ModelState);
            }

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
