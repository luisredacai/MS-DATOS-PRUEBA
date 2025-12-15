using api.Application.Services;
using domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/clientcrm")]
[Tags("1. ClientsCrm")]
public class ClientCrmController : Controller
{
    private readonly IClientCrmService clientcrmService;

    public ClientCrmController(IClientCrmService clientcrmService)
    {
        this.clientcrmService = clientcrmService;
    }

    [AllowAnonymous]
    [HttpPost("create-client-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientCrm([FromBody] ClientCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientCrmAsync(request);
        return StatusCode(201, result);
    }
    [AllowAnonymous]
    [HttpPost("create-clientcorreo-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientCorreoCrm([FromBody] ClientCorreoCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientCorreoCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientphone-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientPhoneCrm([FromBody] ClientPhoneCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientPhoneCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientmeeting-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientMeetingCrm([FromBody] ClientMeetingCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientMeetingCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("guardar-cliente-por-usuario-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGuardarClientePorUsuario([FromBody] ClientCrmGuardarClientePorUsuario request)
    {
        OperationResult result = await clientcrmService.GuardarClientePorUsuarioCrmAsync(request);
        return StatusCode(200, result);
    }
    
    [AllowAnonymous]
    [HttpPost("guardar-cliente-usuario-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGuardarClienteUsuario([FromBody] ClientCrmGuardarClienteUsuario request)
    {
        OperationResult result = await clientcrmService.GuardarClienteUsuarioCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("update-estado-reunion-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmUpdateEstadoReunionPorCliente([FromBody] ClientCrmUpdateEstadoReunionPorCliente request)
    {
        OperationResult result = await clientcrmService.UpdateEstadoReunionPorClienteCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-reunion-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteReunionCliente([FromBody] ClientCrmDeleteReunionCliente request)
    {
        OperationResult result = await clientcrmService.DeleteReunionClienteCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-llamada-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteLlamadaCliente([FromBody] ClientCrmDeleteLlamadaCliente request)
    {
        OperationResult result = await clientcrmService.DeleteLlamadaClienteCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-correo-contacto-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteCorreoContacto([FromBody] ClientCrmDeleteCorreoContacto request)
    {
        OperationResult result = await clientcrmService.DeleteCorreoContactoCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpGet("get-correo-contacto-crm")]
    [ProducesResponseType(typeof(ClientCrmGetCorreoContacto_Respuesta), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGetCorreoContacto([FromQuery] ClientCrmGetCorreoContacto request)
    {
        ClientCrmGetCorreoContacto_Respuesta result = await clientcrmService.GetCorreoContactoCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-telefono-contacto-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteTelefonoContacto([FromBody] ClientCrmDeleteTelefonoContacto request)
    {
        OperationResult result = await clientcrmService.DeleteTelefonoContactoCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-direccion-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteDireccionCliente([FromBody] ClientCrmDeleteDireccionCliente request)
    {
        OperationResult result = await clientcrmService.DeleteDireccionClienteCrmAsync(request);
        return StatusCode(200, result);
    }

    [AllowAnonymous]
    [HttpGet("get-correo-por-id-contacto-crm")]
    [ProducesResponseType(typeof(ClientCrmGetCorreoPorIdContacto_Respuesta), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGetCorreoPorIdContacto([FromQuery] ClientCrmGetCorreoPorIdContacto request)
    {
        ClientCrmGetCorreoPorIdContacto_Respuesta result = await clientcrmService.GetCorreoPorIdContactoCrmAsync(request);
        return StatusCode(200, result);
    }
}

