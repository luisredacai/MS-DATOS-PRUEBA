using Domain.Entities;
using Application.DTO.Correo;
using Application.Services;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("4. Correos")]
public class CorreosController : ControllerBase
{
    private readonly ICorreoService correoService;

    public CorreosController(ICorreoService correoService)
    {
        this.correoService = correoService;
    }

    [AllowAnonymous]
    [HttpGet("by-id-contacto")]
    [ProducesResponseType(typeof(PaginatedResponse<CorreoListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarCorreosPorContacto([FromQuery] CorreoByContactoFilterRequestDto request)
    {
        return Ok(await correoService.GetCorreosByContactoAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearCorreo([FromBody] CorreoCreateRequestDto request)
    {
        var result = await correoService.CreateCorreoAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarCorreo([FromBody] CorreoDeleteRequestDto request)
    {
        var result = await correoService.DeleteCorreoAsync(request);
        return Ok(result);
    }
}