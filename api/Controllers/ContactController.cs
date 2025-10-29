using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using api.Application.Services;
using api.Application.DTO.Contact;
using domain.Entities;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/contacts")]
[Tags("3. Contacts")]
public class ContactController : ControllerBase
{
    private readonly IContactService contactService;

    public ContactController(IContactService contactService)
    {
        this.contactService = contactService;
    }

    [AllowAnonymous]
    [HttpGet("by-client-id")]
    [ProducesResponseType(typeof(PaginatedResponse<ContactList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListContacts([FromQuery] ContactFilterRequestDto request)
    {
        return Ok(await contactService.GetContactsByClientIdAsync(request));
    }

    [AllowAnonymous]
    [HttpGet("by-id-contact")]
    [ProducesResponseType(typeof(PaginatedResponse<ContactByIdList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListContactsById([FromQuery] ContactByIdFilterRequestDto request)
    {
        return Ok(await contactService.GetContactsByIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateContact([FromBody] ContactCreate request)
    {
        OperationResult result = await contactService.CreateContactAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateContact([FromBody] ContactUpdate request)
    {
        OperationResult result = await contactService.UpdateContactAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteContact([FromBody] ContactDelete request)
    {
        OperationResult result = await contactService.DeleteContactAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPut("update-authorized")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateContactAuthorized([FromBody] ContactAuthorized request)
    {
        OperationResult result = await contactService.UpdateContactAuthorizedAsync(request);
        return Ok(result);
    }
}