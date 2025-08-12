using Domain.Entities;
using Application.DTO.Direccion;
using Application.Services;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("2. Direcciones")]
public class DireccionesController : ControllerBase
{
    private readonly IDireccionService direccionService;

    public DireccionesController(IDireccionService direccionService)
    {
        this.direccionService = direccionService;
    }

    [AllowAnonymous]
    [HttpGet("by-num-documento")]
    [ProducesResponseType(typeof(PaginatedResponse<DireccionListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarDirecciones([FromQuery] DireccionFilterRequestDto request)
    {
        return Ok(await direccionService.GetDireccionesListAsync(request));
    }

    [AllowAnonymous]
    [HttpGet("by-id-direccion")]
    [ProducesResponseType(typeof(PaginatedResponse<DireccionByIdListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarDireccionesById([FromQuery] DireccionByIdFilterRequestDto request)
    {
        return Ok(await direccionService.GetDireccionesByIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CrearDireccion([FromBody] DireccionCreateRequestDto request)
    {
        var result = await direccionService.CreateDireccionAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ActualizarDireccion([FromBody] DireccionUpdateRequestDto request)
    {
        var result = await direccionService.UpdateDireccionAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarDireccion([FromBody] DireccionDeleteRequestDto request)
    {
        var result = await direccionService.DeleteDireccionAsync(request);
        return Ok(result);
    }
}
