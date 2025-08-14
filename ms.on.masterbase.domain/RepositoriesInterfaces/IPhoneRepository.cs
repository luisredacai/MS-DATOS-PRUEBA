using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IPhoneRepository
{
    Task<(List<PhoneList> phones, int totalRecords)> GetPhonesByContactAsync(PhoneByContactFilter filter);
    Task<OperationResult> CreatePhoneAsync(PhoneCreate request);
    Task<OperationResult> DeletePhoneAsync(PhoneDelete request);
}