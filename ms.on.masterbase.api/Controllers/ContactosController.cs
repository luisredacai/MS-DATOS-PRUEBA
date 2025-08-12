using Domain.Entities;
using Application.DTO.Contacto;
using Application.Services;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("3. Contactos")]
public class ContactosController : ControllerBase
{
    private readonly IContactoService contactoService;

    public ContactosController(IContactoService contactoService)
    {
        this.contactoService = contactoService;
    }

    [AllowAnonymous]
    [HttpGet("by-num-documento")]
    [ProducesResponseType(typeof(PaginatedResponse<ContactoListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarContactos([FromQuery] ContactoFilterRequestDto request)
    {
        return Ok(await contactoService.GetContactosListAsync(request));
    }

    [AllowAnonymous]
    [HttpGet("by-id-contacto")]
    [ProducesResponseType(typeof(PaginatedResponse<ContactoByIdListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarContactosById([FromQuery] ContactoByIdFilterRequestDto request)
    {
        return Ok(await contactoService.GetContactosByIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearContacto([FromBody] ContactoCreateRequestDto request)
    {
        var result = await contactoService.CreateContactoAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ActualizarContacto([FromBody] ContactoUpdateRequestDto request)
    {
        var result = await contactoService.UpdateContactoAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarContacto([FromBody] ContactoDeleteRequestDto request)
    {
        var result = await contactoService.DeleteContactoAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPut("update-autorizado")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ActualizarContactoAutorizado([FromBody] ContactoAutorizadoRequestDto request)
    {
        var result = await contactoService.UpdateContactoAutorizadoAsync(request);
        return Ok(result);
    }
}