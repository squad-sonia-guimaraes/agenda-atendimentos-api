using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/expedientes")]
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
        [HttpPost]
        [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CriarExpediente([FromBody] RequestCriarExpediente request)
        {
            try
            {
                var resultado = await _expedienteService.CriarExpediente(request);
                return StatusCode(StatusCodes.Status201Created, resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Lista todos os expedientes de uma profissional autenticada.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ResponseExpediente>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<ResponseExpediente>>> Listar()
        {
            var expedientes = await _expedienteService.ObterExpedientes();
            return Ok(expedientes);
        }

        /// <summary>
        /// Atualiza um expediente de uma profissional autenticada.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ResponseExpediente>> Atualizar(int id, [FromBody] RequestAtualizarExpediente request)
        {
            try
            {
                var atualizado = await _expedienteService.AtualizarExpediente(id, request);
                if (atualizado is null)
                    return NotFound(new { mensagem = "Expediente não encontrado." });

                return Ok(atualizado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Deleta um expediente de uma profissional autenticada.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Remover(int id)
        {
            var removido = await _expedienteService.RemoverExpediente(id);
            if (!removido)
                return NotFound(new { mensagem = "Expediente não encontrado." });

            return NoContent();
        }
    }
}