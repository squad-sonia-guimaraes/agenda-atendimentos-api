using AgendaAtendimentos.DTOs.Expediente;
using AgendaAtendimentos.Services;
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
    }
}