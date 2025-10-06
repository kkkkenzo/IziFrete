using IziFrete.Models;
using IziFrete.Services;
using Microsoft.AspNetCore.Mvc;

namespace IziFrete.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreteController : ControllerBase
    {
        private readonly FreteService _freteService;

        public FreteController()
        {
            _freteService = new FreteService();
        }

        [HttpPost("calcular")]
        public ActionResult<FreteResponse> Calcular([FromBody] FreteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CepOrigem) || string.IsNullOrWhiteSpace(request.CepDestino))
                return BadRequest("CEPs inválidos.");

            var resultado = _freteService.Calcular(request);
            return Ok(resultado);
        }
    }
}
