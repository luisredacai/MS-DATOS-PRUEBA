using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IProspectRepository
{
    Task<(IEnumerable<ProspectList> feasibilities, int totalRecords)> GetMassProspectLoadHeaderAsync(ProspectFilter filter);
    Task<(IEnumerable<ProspectDetailList> feasibilities, int totalRecords)> GetMassProspectLoadDetailAsync(ProspectDetailFilter filter);
    Task<OperationResult> UpdateMassProspectLoadHeaderStateAsync(ProspectUpdateState request);
    Task<OperationResult> CreateMassProspectLoadHeaderAsync(ProspectHeaderCreate request);
}