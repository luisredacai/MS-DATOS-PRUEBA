using Microsoft.AspNetCore.Mvc;
using Application.Services;
using Application.DTO.Server;
using Microsoft.AspNetCore.Authorization;
using lib.on.middleware.Models;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServersController : ControllerBase
{
    private readonly IServerService serverService;

    public ServersController(IServerService serverService)
    {
        this.serverService = serverService;
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("paged")]
    [ProducesResponseType(typeof(PaginatedResponse<ServerItemListResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetServers([FromQuery] ServerFilterRequestDto request)
    {
        return Ok(await serverService.GetServersListAsync(request));
    }

    [AllowAnonymous]
    [HttpGet]
    [Route("{id:int}")]
    [ProducesResponseType(typeof(ServerItemListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetServer(int id)
    {
        return Ok(await serverService.GetServerByIdAsync(id));
    }

    [AllowAnonymous]
    [HttpPost]
    [Route("create")]
    [ProducesResponseType(typeof(ServerItemListResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateServer([FromBody] ServerRequestDto request)
    {
        return StatusCode(201, await serverService.CreateServerAsync(request));
    }

    [AllowAnonymous]
    [HttpPut]
    [Route("update/{id}")]
    [ProducesResponseType(typeof(ServerItemListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateServer(int id, [FromBody] ServerRequestDto request)
    {
        return Ok(await serverService.UpdateServerAsync(id, request));
    }

    [AllowAnonymous]
    [HttpDelete()]
    [Route("delete/{id}")]
    [ProducesResponseType(typeof(ServerItemListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteServer(int id)
    {
        return Ok(await serverService.DeleteServerAsync(id));
    }
} 