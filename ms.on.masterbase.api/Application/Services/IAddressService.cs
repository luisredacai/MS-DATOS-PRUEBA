using Domain.Entities;
using Application.DTO.Address;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IAddressService
{
    Task<PaginatedResponse<AddressList>> GetAddressesListAsync(AddressFilterRequestDto filter);
    Task<PaginatedResponse<AddressByIdList>> GetAddressesByIdAsync(AddressByIdFilterRequestDto filter);
    Task<OperationResult> CreateAddressAsync(AddressCreate request);
    Task<OperationResult> UpdateAddressAsync(AddressUpdate request);
    Task<OperationResult> DeleteAddressAsync(AddressDelete request);
}
