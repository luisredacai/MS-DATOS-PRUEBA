using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IFactibilityRepository
{
    Task<(List<FactibilityList> feasibilities, int totalRecords)> GetFeasibilitiesBySimulatorIdAsync(FactibilityFilter filter);
    Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request);
    Task<(List<FactibilityListPending> feasibilities, int totalRecords)> GetFeasibilitiesPending(FactibilityCreate request);
}
