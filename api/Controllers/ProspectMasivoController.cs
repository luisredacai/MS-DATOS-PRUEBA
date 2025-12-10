using api.Application.DTO.MasivoProspectTemp;
using api.Application.Services;
using domain.Entities;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/prospect-masivo")]
[Tags("1. ProspectMasivo")]
public class ProspectMasivoController : Controller
{
    private readonly IProspectMasivoService prospectMasivoService;
    public ProspectMasivoController(IProspectMasivoService prospectMasivoService)
    {
        this.prospectMasivoService = prospectMasivoService;
    }

    [AllowAnonymous]
    [HttpGet("paged")]
    [ProducesResponseType(typeof(PaginatedResponse<MasivoProspectoList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMasivoProspectoListAsync([FromQuery] ProspectMasivoListRequestDTO request)
    {
        return Ok(await prospectMasivoService.GetMasivoProspectoListAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateMasivoProspectoAsync([FromBody] ProspectoMasivoCreateRequestDTO request)
    {
        OperationResult result = await prospectMasivoService.CreateMasivoProspectoAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateMasivoProspectAsync([FromBody] ProspectMasivoUpdateRequestDTO request)
    {
        OperationResult result = await prospectMasivoService.UpdateMasivoProspectAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("update-estado")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateMasivoProspectEstadoAsync([FromBody] ProspectMasivoUpdateEstadoRequestDTO request)
    {
        OperationResult result = await prospectMasivoService.UpdateMasivoProspectEstadoAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpDelete("delete-by-id/{idProspectMasivo}")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteMasivoProspectAsync(int idProspectMasivo)
    {
        OperationResult result = await prospectMasivoService.DeleteMasivoProspectAsync(idProspectMasivo);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("update-score")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateMasivoProspectEstadoScoreAsync([FromBody] ProspectMasivoUpdateScoreRequestDTO request)
    {
        OperationResult result = await prospectMasivoService.UpdateMasivoProspectEstadoScoreAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPost("migrate")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MigrateToClienteAsync([FromBody] ProspectMasivoMigrarRequestDTO request)
    {
        OperationResult result = await prospectMasivoService.MigrateToClienteAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpGet("prospect-masivo-by-id/{idProspectMasivo}")]
    [ProducesResponseType(typeof(FiscalInformation), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMasivoProspectById(int idProspectMasivo)
    {
        MasivoProspectoDetail? result = await prospectMasivoService.GetMasivoProspectById(idProspectMasivo);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
}

