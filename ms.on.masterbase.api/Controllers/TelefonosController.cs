using Domain.Entities;
using Application.DTO.Telefono;
using Application.Services;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("5. Telefonos")]
public class TelefonosController : ControllerBase
{
    private readonly ITelefonoService telefonoService;

    public TelefonosController(ITelefonoService telefonoService)
    {
        this.telefonoService = telefonoService;
    }

    [AllowAnonymous]
    [HttpGet("by-id-contacto")]
    [ProducesResponseType(typeof(PaginatedResponse<TelefonoListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarTelefonosPorContacto([FromQuery] TelefonoByContactoFilterRequestDto request)
    {
        return Ok(await telefonoService.GetTelefonosByContactoAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearTelefono([FromBody] TelefonoCreateRequestDto request)
    {
        var result = await telefonoService.CreateTelefonoAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarTelefono([FromBody] TelefonoDeleteRequestDto request)
    {
        var result = await telefonoService.DeleteTelefonoAsync(request);
        return Ok(result);
    }
}