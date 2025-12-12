using lib.on.middleware.Models;
using api.Application.DTO.Address;
using domain.Entities;

namespace api.Application.Services;

public interface IAddressService
{
    Task<PaginatedResponse<AddressList>> GetAddressesByClientIdAsync(AddressFilterRequestDto filter);
    Task<PaginatedResponse<AddressByIdList>> GetAddressesByIdAsync(AddressByIdFilterRequestDto filter);
    Task<OperationResult> CreateAddressAsync(AddressCreate request);
    Task<OperationResult> UpdateAddressAsync(AddressUpdate request);
    Task<OperationResult> DeleteAddressAsync(AddressDelete request);
    Task<OperationResult> UpdateAddressFiscalAsync(AddressFiscal request);
}
