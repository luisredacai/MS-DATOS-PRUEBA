using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using api.Application.Services;
using api.Application.DTO.Address;
using domain.Entities;

namespace api.Controllers;

[ApiController]
[Route("api/ms-on-bss-customerservice-d/addresses")]
[Tags("2. Addresses")]
public sealed class ClientAddressController : ControllerBase
{
    private readonly IAddressService addressService;

    public ClientAddressController(IAddressService addressService)
    {
        this.addressService = addressService;
    }

    [AllowAnonymous]
    [HttpGet("by-client-id")]
    [ProducesResponseType(typeof(PaginatedResponse<AddressList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAddressesByClientId([FromQuery] AddressFilterRequestDto request)
    {
        return Ok(await addressService.GetAddressesByClientIdAsync(request));
    }

    [AllowAnonymous]
    [HttpGet("by-address-id")]
    [ProducesResponseType(typeof(PaginatedResponse<AddressByIdList>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAddressesById([FromQuery] AddressByIdFilterRequestDto request)
    {
        return Ok(await addressService.GetAddressesByIdAsync(request));
    }

    [AllowAnonymous]
    [HttpPost("create")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAddress([FromBody] AddressCreate request)
    {
        OperationResult result = await addressService.CreateAddressAsync(request);
        return StatusCode(201, result);
    }

    [AllowAnonymous]
    [HttpPut("update")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAddress([FromBody] AddressUpdate request)
    {
        OperationResult result = await addressService.UpdateAddressAsync(request);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpDelete("delete")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAddress([FromBody] AddressDelete request)
    {
        OperationResult result = await addressService.DeleteAddressAsync(request);
        return Ok(result);
    }
    [AllowAnonymous]
    [HttpPut("update-fiscal")]
    [ProducesResponseType(typeof(OperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAddressFiscal([FromBody] AddressFiscal request)
    {
        OperationResult result = await addressService.UpdateAddressFiscalAsync(request);
        return Ok(result);
    }
}
