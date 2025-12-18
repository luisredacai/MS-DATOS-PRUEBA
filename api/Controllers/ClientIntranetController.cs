using api.Application.Services;
using domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/ms-on-intranet-customerservice-d/clientintranet")]
    [Tags("1. ClientsIntranet")]
    public class ClientIntranetController : Controller
    {
        private readonly IClientIntranetService clientcrmService;

        public ClientIntranetController(IClientIntranetService clientcrmService)
        {
            this.clientcrmService = clientcrmService;
        }
        [AllowAnonymous]
        [HttpPost("create-client-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateClientIntranet([FromBody] ClientCrmCreate request)
        {
            OperationResult result = await clientcrmService.CreateClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}
