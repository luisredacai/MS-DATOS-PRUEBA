using lib.on.middleware.Models;
using Domain.Entities;
using Application.DTO.Factibility;
namespace Application.Services;

public interface IFactibilityService
{
    Task<PaginatedResponse<FactibilityList>> GetFeasibilitiesBySimulatorIdAsync(FactibilityByIdSimulatorFilterRequestDto filter);
    Task<List<FactibilityListPending>>GetFeasibilitiesPending(FactibilityCreate filter);
    Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request);
}
