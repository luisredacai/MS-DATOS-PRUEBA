using api.Application.DTO.CreditScore;
using api.Application.Services.CreditScore;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/credit-score")]
public sealed class CreditScoreMassiveController : ControllerBase
{
    private readonly ICreditScoreMassiveService creditScoreMassiveService;

    public CreditScoreMassiveController(ICreditScoreMassiveService creditScoreMassiveService) =>
        this.creditScoreMassiveService = creditScoreMassiveService;

    [HttpGet("massive-config")]
    public async Task<IActionResult> GetMassiveConfig([FromQuery] CreditScoreMassiveConfigQueryDto request)
    {
        return Ok(await creditScoreMassiveService.GetMassiveConfigAsync(request));
    }

    [HttpPost("massive")]
    public async Task<IActionResult> CreateMassiveBatch([FromBody] CreditScoreMassiveRequestDto request)
    {
        return Ok(await creditScoreMassiveService.CreateMassiveBatchAsync(request));
    }
}
