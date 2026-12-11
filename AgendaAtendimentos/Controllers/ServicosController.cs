using AgendaAtendimentos.DTOs.Servico;
using AgendaAtendimentos.Extensions;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers;

/// <summary>
/// Gerenciamento do catálogo de serviços oferecidos pela profissional autenticada.
/// </summary>
/// <remarks>
/// No cadastro e na atualização, espaços extras do nome são reduzidos a um único
/// espaço antes da validação de tamanho e da verificação de duplicidade.
/// </remarks>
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
    public async Task<IActionResult> Listar()
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var servicos = await _service.ListarTodosAsync(profissionalId);

            return Ok(servicos);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Buscar(int id)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.BuscarPorIdAsync(
                id, profissionalId);

            return Ok(servico);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Serviço não encontrado.",
                detail: ex.Message);
        }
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
    /// <response code="409">Já existe um serviço com o mesmo nome, duração e preço.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CriarServicoRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.CadastrarAsync(
                request, profissionalId);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = servico.ServicoId },
                servico);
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
            return RespostaServicoDuplicado(ex);
        }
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
    /// <response code="409">Já existe outro serviço com o mesmo nome, duração e preço.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ServicoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(
        int id,
        [FromBody] AtualizarServicoRequest request)
    {
        try
        {
            var profissionalId = User.ObterProfissionalId();

            var servico = await _service.AtualizarAsync(
                id, request, profissionalId);

            return Ok(servico);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RespostaNaoAutorizada(ex);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Serviço não encontrado.",
                detail: ex.Message);
        }
        catch (ArgumentException ex)
        {
            return RespostaValidacao(ex);
        }
        catch (InvalidOperationException ex)
        {
            return RespostaServicoDuplicado(ex);
        }
    }

    /// <summary>
    /// Exclui (inativa) um serviço da profissional autenticada caso não possua agendamentos pendentes.
    /// O histórico de agendamentos é mantido.
    /// </summary>
    /// <param name="id">Identificador do serviço a ser excluído.</param>
    /// <response code="204">Serviço excluído com sucesso.</response>
    /// <response code="401">Usuário não autenticado ou token JWT inválido.</response>
    /// <response code="404">Serviço não encontrado para a profissional autenticada.</response>
    /// <response code="409">Não é permitido excluir um serviço que possui agendamentos com status Agendado.</response>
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
                title: "Serviço não encontrado.",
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

    private IActionResult RespostaServicoDuplicado(
        InvalidOperationException ex)
    {
        return Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Serviço já cadastrado.",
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