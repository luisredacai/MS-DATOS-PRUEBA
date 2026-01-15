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
        [HttpPut("guardar-client-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> UpdateClientIntranet([FromBody] ClientIntranetUpdate request)
        {
            OperationResult result = await clientIntranetService.UpdateClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpGet("Get-client-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> GetClientIntranet([FromQuery] ClientConsult request)
        {
            ClientCrmGetRespuesta result = await clientIntranetService.GetClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("Get-direccion-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> GetDireccionIntranet([FromQuery] DireccionConsult request)
        {
            DireccionGetRespuesta result = await clientIntranetService.GetDireccionIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("keep-address-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> KeepAddressIntranet([FromBody] KeepAddressUpdate request)
        {
            OperationResult result = await clientIntranetService.KeepAddressIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("keep-contact-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> KeepContactIntranet([FromBody] KeepContactCreate request)
        {
            OperationResult result = await clientIntranetService.KeepContactIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPost("insert-product-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult> InsertProductIntranet([FromBody] ProductInsert request)
        {
            OperationResult result = await clientIntranetService.InsertProductIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [AllowAnonymous]
        [HttpPut("update-clientcomercial-intranet")]
        [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
        public async Task<IActionResult>ClientIntranetGuardar([FromBody] ClientIntranetGuardar request)
        {
            OperationResult result = await clientIntranetService.GuardarClientIntranetAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}
