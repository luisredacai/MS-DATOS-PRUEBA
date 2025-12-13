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
    [HttpPost("update-client-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientCrm([FromBody] ClientCrmUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("update-clientmeeting-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientMeetingCrm([FromBody] ClientMeetingCrmUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientMeetingCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("update-clientaddress-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateClientAddressCrm([FromBody] ClientAddressUpdate request)
    {
        OperationResult result = await clientcrmService.UpdateClientAddressCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientaddress-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientAddressCrm([FromBody] ClientAddressCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientAddressCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-clientcontact-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateClientContactCrm([FromBody] ClientContactCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateClientContactCrmAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-correocontact-crm")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateCorreoContactCrm([FromBody] CorreoContactCrmCreate request)
    {
        OperationResult result = await clientcrmService.CreateCorreoContactCrmAsync(request);
        return StatusCode(201, result);
    }
}

