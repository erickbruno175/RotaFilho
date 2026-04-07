using Microsoft.AspNetCore.Mvc;
using RotaFilho.ApiRequest;
using RotaFilho.ApiResponse;
using RotaFilho.DTO;
using RotaFilho.Entity;
using RotaFilho.Services;
using System.Net;

namespace RotaFilho.Controllers
{
    [Route("api")]
    [ApiController]
    public class DeviceController : ControllerBase
    {
        private readonly FilhoService _filhoService;

        public DeviceController(FilhoService filhoService)
        {
            _filhoService = filhoService;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="activationCode"></param>
        /// <returns></returns>

        [HttpGet("by-activation-code/{activationCode}")]
        [ProducesResponseType(typeof(IdFilhoResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> FindChildByActivationCode(string activationCode)
        {
            var filho = await _filhoService.GetByActivationCode(activationCode);

            if (filho == null)
                return NotFound(new
                {
                    message = "Filho não encontrado"
                });

            return Ok(new IdFilhoResponse
            {
                Id = filho.Id
            });
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// 

        [HttpPost("activate-device")]
        [ProducesResponseType(typeof(DispositivoResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateDevice([FromBody] DispositivoRequest dto)
        {
            var dispositivo = new Dispositivo
            {
                NomeDispositivo = dto.NomeDispositivo,
                Modelo = dto.Modelo,
                FilhoId = dto.FilhoId
            };

            var resultado = await _filhoService.ActivateDevice(dto);

            return Ok(resultado);
        }


        /// <summary>
        /// 🔎 Busca um dispositivo pelo ID.
        /// </summary>
        /// <param name="id">
        /// Identificador único do dispositivo.
        /// </param>
        /// <returns>
        /// Retorna os dados do dispositivo (DispositivoResponse) caso encontrado.
        /// </returns>
        /// <response code="200">
        /// Dispositivo encontrado com sucesso.
        /// </response>
        /// <response code="404">
        /// Dispositivo não encontrado.
        /// </response>
        /// <response code="500">
        /// Erro interno no servidor.
        /// </response>
        /// <remarks>
        /// Este endpoint realiza apenas a consulta do dispositivo.
        /// Nenhuma alteração é feita no estado do device.
        /// </remarks>
        /// <summary>
        /// 🔎 Obtém os detalhes de um dispositivo pelo ID.
        /// </summary>
        /// <param name="id">Identificador do dispositivo.</param>
        /// <returns>Dados detalhados do dispositivo.</returns>
        [HttpGet("device/{id}")]
        [ProducesResponseType(typeof(DispositivoDetalheResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetDeviceById(int id)
        {
            try
            {
                var resultado = await _filhoService.FindDevice(id);

                if (resultado == null)
                    return NotFound("Dispositivo não encontrado.");

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                // ideal: logar erro aqui
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

    }
}
