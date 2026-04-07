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
    [ProducesResponseType(typeof(ApiResponse<FilhoIdDTO>), 200)]
    [ProducesResponseType(404)]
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
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ActivateDevice([FromBody] DispositivoRequest dto)
    {
        var result = await _service.ActivateDevice(dto);

        return Ok(new ApiResponse<DispositivoDetalheDTO>
        {
            Success = true,
            Message = "Dispositivo ativado",
            Data = result
        });
    }

    [HttpGet("device/{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetDevice(int id)
    {
        var result = await _service.FindDevice(id);

        return Ok(new ApiResponse<DispositivoIdDTO>
        {
            Success = true,
            Message = "Dispositivo encontrado",
            Data = result
        });
    }
}