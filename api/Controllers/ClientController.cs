using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using lib.on.middleware.Models;
using api.Application.Services;
using api.Application.DTO.Client;
using domain.Entities;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/clients")]
[Tags("1. Clients")]
public class ClientController : ControllerBase
{
    private readonly IClientService clientService;

    public ClientController(IClientService clientService)
    {
        this.clientService = clientService;
    }

    // 1. Listar clientes (listarClientes)
    [AllowAnonymous]
    [HttpGet("paged")]
    [ProducesResponseType(typeof(PaginatedResponse<ClientDetailListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarClientes([FromQuery] ClientFilterRequestDto request)
    {
        return Ok(await clientService.GetClientsListAsync(request));
    }

    // 2. Listar cliente por ID (listarClienteById)
    [AllowAnonymous]
    [HttpGet("pageId")]
    [ProducesResponseType(typeof(ClientDetailListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarClienteById([FromQuery] ClientFilterRequestDto request)
    {
        ClientDetailListResponseDto? result = await clientService.GetClientByIdAsync(request);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    // 3. Crear cliente BSS (crearClienteBss)
    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearClienteBss([FromBody] ClientRequestDto request)
    {
        OperationResult result = await clientService.CreateClientAsync(request);
        return StatusCode(201, result);
    }

    // 4. Editar cliente BSS (editarClienteBss)
    [AllowAnonymous]
    [HttpPut("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EditarClienteBss([FromBody] ClientUpdateRequestDto request)
    {
        OperationResult result = await clientService.UpdateClientAsync(request);
        return Ok(result);
    }

    // 5. Validar cliente (validarCliente)
    [AllowAnonymous]
    [HttpGet("customer-validate")]
    [ProducesResponseType(typeof(ClientValidation), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ValidarCliente(string numeroDocumento)
    {
        ClientValidation? result = await clientService.ValidateClientByNumeroDocumentoAsync(numeroDocumento);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    // 6. Registrar cliente potencial (registrarClientePotencial)
    [AllowAnonymous]
    [HttpPut("update-potential")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegistrarClientePotencial([FromBody] PotentialClientUpdateRequestDto request)
    {
        OperationResult result = await clientService.UpdatePotentialClientAsync(request);
        return Ok(result);
    }

    // 7. Listar clientes prospecto (GetCustomerProspect)
    [AllowAnonymous]
    [HttpGet("customer-prospect")]
    [ProducesResponseType(typeof(PaginatedResponse<CustomerProspectResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCustomerProspect([FromQuery] CustomerProspectRequestDto request)
    {
        return Ok(await clientService.GetCustomerProspectAsync(request));
    }

    // 8. Actualizar tipo de cliente (UpdateTipoCliente)
    [AllowAnonymous]
    [HttpPut("update-client-type")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateTipoCliente([FromBody] UpdateClientTypeRequestDto request)
    {
        OperationResult result = await clientService.UpdateClientTypeAsync(request);
        return Ok(result);
    }

    // 9. Buscar información fiscal (BuscarInfoFiscal)
    [AllowAnonymous]
    [HttpGet("fiscal-information/{numeroDocumento}")]
    [ProducesResponseType(typeof(FiscalInformation), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarInfoFiscal(string numeroDocumento)
    {
        FiscalInformation? result = await clientService.GetFiscalInformationAsync(numeroDocumento);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
}
