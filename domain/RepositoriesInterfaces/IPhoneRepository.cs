using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IPhoneRepository
{
    Task<(IEnumerable<PhoneList> phones, int totalRecords)> GetPhonesByContactIdAsync(PhoneByContactFilter filter);
    Task<OperationResult> CreatePhoneAsync(PhoneCreate request);
    Task<OperationResult> DeletePhoneAsync(PhoneDelete request);
}