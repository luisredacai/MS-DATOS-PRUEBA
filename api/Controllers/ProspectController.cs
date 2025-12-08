using api.Application.DTO.MasivoProspectTemp;
using api.Application.DTO.Prospect;
using api.Application.Services;
using domain.Entities;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/prospect")]
[Tags("1. Prospect")]
public class ProspectController : Controller
{
    private readonly IProspectService prospectService;

    public ProspectController(IProspectService prospectService)
    {
        this.prospectService = prospectService;
    }

    [AllowAnonymous]
    [HttpGet("filter-prospect-header")]
    [ProducesResponseType(typeof(PaginatedResponse<ProspectList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMassProspectLoadHeader([FromQuery] MassProspectFilterRequestDto request)
    {
        return Ok(await prospectService.GetMassProspectLoadHeaderAsync(request));
    }

    [AllowAnonymous]
    [HttpGet("mass-prospect-detail")]
    [ProducesResponseType(typeof(PaginatedResponse<ProspectDetailList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMassProspectLoadDetail([FromQuery] MassProspectDetailFilterRequestDto request)
    {
        return Ok(await prospectService.GetMassProspectLoadDetailAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("update-mass-load-state")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateMassProspectLoadHeaderState([FromBody] ProspectUpdateState request)
    {
        OperationResult result = await prospectService.UpdateMassProspectLoadHeaderStateAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("create-mass-prospect-header")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateMassProspectLoadHeader([FromBody] ProspectHeaderCreate request)
    {
        OperationResult result = await prospectService.CreateMassProspectLoadHeaderAsync(request);
        return StatusCode(201, result);
    }
}

