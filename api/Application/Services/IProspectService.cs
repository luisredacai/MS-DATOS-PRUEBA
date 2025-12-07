using lib.on.middleware.Models;
using api.Application.DTO.Prospect;
using domain.Entities;

namespace api.Application.Services;

public interface IProspectService
{
    Task<PaginatedResponse<ProspectList>> GetMassProspectLoadHeaderAsync(MassProspectFilterRequestDto filter);
    Task<PaginatedResponse<ProspectDetailList>> GetMassProspectLoadDetailAsync(MassProspectDetailFilterRequestDto filter);
    Task<OperationResult> UpdateMassProspectLoadHeaderStateAsync(ProspectUpdateState filter);
    Task<OperationResult> CreateMassProspectLoadHeaderAsync(ProspectHeaderCreate filter);

    
}
