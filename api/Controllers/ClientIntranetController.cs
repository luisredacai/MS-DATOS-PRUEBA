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
        private readonly IClientIntranetService clientIntranetService;

        public ClientIntranetController(IClientIntranetService clientcrmService)
        {
            this.clientIntranetService = clientcrmService;
        }
        
        [AllowAnonymous]
        [HttpPost("update-client-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateClientIntranet([FromBody] ClientIntranetUpdate request)
        {
            OperationResult result = await clientIntranetService.UpdateClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("guardar-client-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult>ClientIntranetGuardar([FromBody] ClientIntranetGuardar request)
        {
            OperationResult result = await clientIntranetService.GuardarClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}
