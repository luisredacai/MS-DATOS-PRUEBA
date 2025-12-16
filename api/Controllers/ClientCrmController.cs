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
        return StatusCode(StatusCodes.Status201Created, result);
    }
    [AllowAnonymous]
    [HttpPost("create-clientcorreo-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientCorreoCrm([FromBody] ClientCorreoCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientCorreoCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientphone-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientPhoneCrm([FromBody] ClientPhoneCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientPhoneCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientmeeting-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientMeetingCrm([FromBody] ClientMeetingCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientMeetingCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("update-client-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientCrm([FromBody] ClientCrmUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("update-clientmeeting-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientMeetingCrm([FromBody] ClientMeetingCrmUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientMeetingCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("update-clientaddress-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientAddressCrm([FromBody] ClientAddressUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientAddressCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("update-clientcall-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientCallCrm([FromBody] ClientCallUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientCallCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientaddress-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientAddressCrm([FromBody] ClientAddressCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientAddressCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientcontact-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientContactCrm([FromBody] ClientContactCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientContactCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-correocontact-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCorreoContactCrm([FromBody] CorreoContactCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateCorreoContactCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-phonecontact-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreatePhoneContactCrm([FromBody] PhoneContactCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreatePhoneContactCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientcall-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientCallCrm([FromBody] ClientCallCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientCallCrmAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-correoclient-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteCorreoClientCrm([FromBody] ClientCorreoCrmDelete request)
    {
        OperationResult result = await clientcrmService.DeleteCorreoClientCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-phoneclient-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeletePhoneClientCrm([FromBody] ClientPhoneCrmDelete request)
    {
        OperationResult result = await clientcrmService.DeletePhoneClientCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpPost("guardar-cliente-por-usuario-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGuardarClientePorUsuario([FromBody] ClientCrmGuardarClientePorUsuario request)
    {
        OperationResult result = await clientcrmService.GuardarClientePorUsuarioCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }
    
    [AllowAnonymous]
    [HttpPost("guardar-cliente-usuario-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGuardarClienteUsuario([FromBody] ClientCrmGuardarClienteUsuario request)
    {
        OperationResult result = await clientcrmService.GuardarClienteUsuarioCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("update-estado-reunion-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmUpdateEstadoReunionPorCliente([FromBody] ClientCrmUpdateEstadoReunionPorCliente request)
    {
        OperationResult result = await clientcrmService.UpdateEstadoReunionPorClienteCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-reunion-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteReunionCliente([FromBody] ClientCrmDeleteReunionCliente request)
    {
        OperationResult result = await clientcrmService.DeleteReunionClienteCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-llamada-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteLlamadaCliente([FromBody] ClientCrmDeleteLlamadaCliente request)
    {
        OperationResult result = await clientcrmService.DeleteLlamadaClienteCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-correo-contacto-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteCorreoContacto([FromBody] ClientCrmDeleteCorreoContacto request)
    {
        OperationResult result = await clientcrmService.DeleteCorreoContactoCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpGet("get-correo-contacto-crm")]
    [ProducesResponseType(typeof(ClientCrmGetCorreoContactoRespuesta), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGetCorreoContacto([FromQuery] ClientCrmGetCorreoContacto request)
    {
        ClientCrmGetCorreoContactoRespuesta result = await clientcrmService.GetCorreoContactoCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-telefono-contacto-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteTelefonoContacto([FromBody] ClientCrmDeleteTelefonoContacto request)
    {
        OperationResult result = await clientcrmService.DeleteTelefonoContactoCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpPost("delete-direccion-cliente-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmDeleteDireccionCliente([FromBody] ClientCrmDeleteDireccionCliente request)
    {
        OperationResult result = await clientcrmService.DeleteDireccionClienteCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [AllowAnonymous]
    [HttpGet("get-correo-por-id-contacto-crm")]
    [ProducesResponseType(typeof(ClientCrmGetCorreoPorIdContactoRespuesta), StatusCodes.Status200OK)]
    public async Task<IActionResult> ClientCrmGetCorreoPorIdContacto([FromQuery] ClientCrmGetCorreoPorIdContacto request)
    {
        ClientCrmGetCorreoPorIdContactoRespuesta result = await clientcrmService.GetCorreoPorIdContactoCrmAsync(request);
        return StatusCode(StatusCodes.Status200OK, result);
    }
}

