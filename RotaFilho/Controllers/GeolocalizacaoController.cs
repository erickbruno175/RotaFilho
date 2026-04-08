using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using RotaFilho.ApiRequest;

namespace RotaFilho.Controllers
{
    [Route("api")]
    [ApiController]
    public class GeolocalizacaoController : ControllerBase
    {

        public GeolocalizacaoController() { }

        [HttpPost("save-location")]
        [ProducesResponseType(StatusCodes.Status200OK)] // Ok para localização salva com sucesso
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Bad Request para dados inválidos
        [ProducesResponseType(StatusCodes.Status500InternalServerError)] // Internal Server Error para erros inesperados

        public async Task<IActionResult> SaveLocation([FromBody] LocalizacaoAtualRequest request)
        {
            return Ok();
        }
    }
}
