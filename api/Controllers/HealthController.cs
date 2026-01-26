using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-intranet-customerservice-d/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult HealthCheck() => Ok(new { message = "healthcheck ok", timestamp = DateTime.UtcNow });
}
