using Microsoft.AspNetCore.Mvc;
using RotaFilho.ApiRequest;
using RotaFilho.ApiResponse;
using RotaFilho.DTO;
using RotaFilho.Services;

[ApiController]
[Route("api")]
public class DeviceController : ControllerBase
{
    private readonly FilhoService _service;

    public DeviceController(FilhoService service)
    {
        _service = service;
    }

    [HttpGet("by-activation-code/{code}")]
    [ProducesResponseType(typeof(ApiResponse<FilhoIdDTO>), 200)] // Ok para código encontrado
    [ProducesResponseType(typeof(ApiResponse<FilhoIdDTO>), 404)] // Not Found para código não encontrado
    [ProducesResponseType(typeof(ApiResponse<FilhoIdDTO>), 400)] // Bad Request para código inválido

    public async Task<IActionResult> GetByCode(string code)
    {
        var result = await _service.GetByActivationCode(code);

        return Ok(new ApiResponse<FilhoIdDTO>
        {
            Success = true,
            Message = "Código encontrado",
            Data = result
        });
    }

    [HttpPost("activate-device")]
    [ProducesResponseType(typeof(ApiResponse<DispositivoIdDTO>), 200)]
    [ProducesResponseType(typeof(ApiResponse<DispositivoIdDTO>), 404)]
    public async Task<IActionResult> ActivateDevice([FromBody] DispositivoRequest dto)
    {
        var result = await _service.ActivateDevice(dto);

        return Ok(new ApiResponse<DispositivoIdDTO>
        {
            Success = true,
            Message = "Dispositivo ativado",
            Data = result
        });
    }

    [HttpGet("device/{idDevice}")]
    [ProducesResponseType(typeof(ApiResponse<DispositivoDetalheDTO>), 200)]
    [ProducesResponseType(typeof(ApiResponse<DispositivoDetalheDTO>), 404)]
    public async Task<IActionResult> GetDevice(int idDevice)
    {
        var result = await _service.FindDevice(idDevice);

        return Ok(new ApiResponse<DispositivoDetalheDTO>
        {
            Success = true,
            Message = "Dispositivo encontrado",
            Data = result
        });
    }
}