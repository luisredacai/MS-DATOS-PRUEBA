using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IAddressRepository
{
    Task<(List<AddressList> addresses, int totalRecords)> GetAddressesByClientIdAsync(AddressFilter filter);
    Task<(List<AddressByIdList> addresses, int totalRecords)> GetAddressesByIdAsync(AddressByIdFilter filter);
    Task<OperationResult> CreateAddressAsync(AddressCreate request);
    Task<OperationResult> UpdateAddressAsync(AddressUpdate request);
    Task<OperationResult> DeleteAddressAsync(AddressDelete request);
}
