using domain.Entities.Factibility;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IFactibilityRepository
{
    Task<(IEnumerable<FactibilityList> feasibilities, int totalRecords)> GetFeasibilitiesBySimulatorIdAsync(FactibilityFilter filter);
    Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request);
    Task<(IEnumerable<FactibilityListPending> feasibilities, int totalRecords)> GetFeasibilitiesPending(FactibilityCreate request);
    Task<OperationResult> UpdateTicketFactibilityAsync(FactibilityUpdateTicket request);
    Task<OperationResult> UpdateFactibilityResponseGponAsync(FactibilityUpdateGpon request);
    Task<OperationResult> UpdateFactibilityResponseOpticoreAsync(FactibilityUpdateOpticore request);
    Task<OperationResult> CreateForwardingFactibilityAsync(FactibilityForwardingRequestDto request);
}
