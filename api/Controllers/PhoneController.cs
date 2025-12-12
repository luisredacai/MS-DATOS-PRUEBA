using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using api.Application.Services;
using api.Application.DTO.Phone;
using domain.Entities;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/phones")]
[Tags("5. Phones")]
public class PhoneController : ControllerBase
{
    private readonly IPhoneService phoneService;

    public PhoneController(IPhoneService phoneService)
    {
        this.phoneService = phoneService;
    }

    [AllowAnonymous]
    [HttpGet("by-contact-id")]
    [ProducesResponseType(typeof(PaginatedResponse<PhoneList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListPhonesByContact([FromQuery] PhoneByContactFilterRequestDto request)
    {
        return Ok(await phoneService.GetPhonesByContactIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreatePhone([FromBody] PhoneCreate request)
    {
        OperationResult result = await phoneService.CreatePhoneAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePhone([FromBody] PhoneDelete request)
    {
        OperationResult result = await phoneService.DeletePhoneAsync(request);
        return Ok(result);
    }
}