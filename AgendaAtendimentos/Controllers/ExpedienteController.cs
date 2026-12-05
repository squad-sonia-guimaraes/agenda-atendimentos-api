using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAtendimentos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpedienteController : ControllerBase
    {
        private readonly IExpedienteService _expedienteService;

        public ExpedienteController(IExpedienteService expedienteService)
        {
            _expedienteService = expedienteService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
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

        [HttpGet("profissional/{profissionalId:int}")]
        [ProducesResponseType(typeof(IEnumerable<ResponseExpediente>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<ResponseExpediente>>> ObterPorProfissional(int profissionalId)
        {
            try
            {
                var expedientes = await _expedienteService.ObterPorProfissionalId(profissionalId);
                return Ok(expedientes);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ResponseExpediente), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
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

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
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