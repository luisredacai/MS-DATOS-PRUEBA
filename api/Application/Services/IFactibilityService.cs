using lib.on.middleware.Models;
using Domain.Entities;
using Application.DTO.Factibility;
using domain.Entities.Factibility;
namespace Application.Services;

public interface IFactibilityService
{
    Task<PaginatedResponse<FactibilityList>> GetFeasibilitiesBySimulatorIdAsync(FactibilityByIdSimulatorFilterRequestDto filter);
    Task<IEnumerable<FactibilityListPending>> GetFeasibilitiesPending(FactibilityCreate filter);
    Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request);
    Task<OperationResult> UpdateTicketFactibilityAsync(FactibilityUpdateTicket request);
    Task<OperationResult> UpdateFactibilityResponseGponAsync(FactibilityUpdateGpon request);
    Task<OperationResult> UpdateFactibilityResponseOpticoreAsync(FactibilityUpdateOpticore request);
    Task<OperationResult> CreateForwardingFactibilityAsync(FactibilityForwardingRequestDto request);
}
