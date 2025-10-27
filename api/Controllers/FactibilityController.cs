using Application.DTO.Factibility;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using lib.on.middleware.Models;
using Domain.Entities;
using System.Net;
using System.Text;
using System.Text.Json;
using System;
using System.Text.Json.Nodes;
using domain.Entities.Factibility;

namespace Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/factibility")]
[Tags("1. Factibility")]
public class FactibilityController : ControllerBase
{
    private readonly IFactibilityService factibilityService;

    public FactibilityController(IFactibilityService factibilityService)
    {
        this.factibilityService = factibilityService;
    }

    // 1. Listar Factibilidades (listarFactibilidades)
    [AllowAnonymous]
    [HttpGet("by-id-simulator")]
    [ProducesResponseType(typeof(PaginatedResponse<FactibilityList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetFeasibilitiesBySimulatorId([FromQuery] FactibilityByIdSimulatorFilterRequestDto request)
    {
        return Ok(await factibilityService.GetFeasibilitiesBySimulatorIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateFactibility([FromBody] FactibilityCreate request)
    {
        OperationResult result = await factibilityService.CreateFactibilityAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update-ticket")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateTicketFactibility([FromBody] FactibilityUpdateTicket request)
    {
        OperationResult result = await factibilityService.UpdateTicketFactibilityAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update-response-gpon")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateFactibilityResponseGpon([FromBody] FactibilityUpdateGpon request)
    {
        OperationResult result = await factibilityService.UpdateFactibilityResponseGponAsync(request);
        return StatusCode(201, result);
    }
    
    [AllowAnonymous]
    [HttpPut("update-response-opticore")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> UpdateFactibilityResponseOpticore([FromBody] FactibilityUpdateOpticore request)
    {
        OperationResult result = await factibilityService.UpdateFactibilityResponseOpticoreAsync(request);
        return StatusCode(201, result);
    }
    
    [AllowAnonymous]
    [HttpPost("create-forwarding-factibility")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateForwardingFactibility([FromBody] FactibilityForwardingRequestDto request)
    {
        OperationResult result = await factibilityService.CreateForwardingFactibilityAsync(request);
        return StatusCode(201, result);
    }
}
