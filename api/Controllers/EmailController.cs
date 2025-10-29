using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using api.Application.Services;
using api.Application.DTO.Email;
using domain.Entities;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/emails")]
[Tags("4. Emails")]
public class EmailController : ControllerBase
{
    private readonly IEmailService emailService;

    public EmailController(IEmailService emailService)
    {
        this.emailService = emailService;
    }

    [AllowAnonymous]
    [HttpGet("by-contact-id")]
    [ProducesResponseType(typeof(PaginatedResponse<EmailList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListPhonesByContact([FromQuery] EmailByContactFilterRequestDto request)
    {
        return Ok(await emailService.GetEmailsByContactIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateEmail([FromBody] EmailCreate request)
    {
        OperationResult result = await emailService.CreateEmailAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmail([FromBody] EmailDelete request)
    {
        OperationResult result = await emailService.DeleteEmailAsync(request);
        return Ok(result);
    }
}