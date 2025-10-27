using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IPhoneRepository
{
    Task<(IEnumerable<PhoneList> phones, int totalRecords)> GetPhonesByContactIdAsync(PhoneByContactFilter filter);
    Task<OperationResult> CreatePhoneAsync(PhoneCreate request);
    Task<OperationResult> DeletePhoneAsync(PhoneDelete request);
}