using System.Collections.Generic;
using System.Threading.Tasks;
using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IAddressRepository
{
    Task<(IEnumerable<AddressList> addresses, int totalRecords)> GetAddressesByClientIdAsync(AddressFilter filter);
    Task<(IEnumerable<AddressByIdList> addresses, int totalRecords)> GetAddressesByIdAsync(AddressByIdFilter filter);
    Task<OperationResult> CreateAddressAsync(AddressCreate request);
    Task<OperationResult> UpdateAddressAsync(AddressUpdate request);
    Task<OperationResult> DeleteAddressAsync(AddressDelete request);
    Task<OperationResult> UpdateAddressFiscalAsync(AddressFiscal request);
}
