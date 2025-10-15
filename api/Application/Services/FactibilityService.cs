using Application.DTO.Factibility;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using Domain.Entities;
using AutoMapper;
using domain.Entities.Factibility;

namespace Application.Services;

public class FactibilityService : IFactibilityService
{
    private readonly IFactibilityRepository factibilityRepository;
    private readonly IMapper mapper;

    public FactibilityService(IFactibilityRepository factibilityRepository, IMapper mapper)
    {
        this.factibilityRepository = factibilityRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<FactibilityList>> GetFeasibilitiesBySimulatorIdAsync(FactibilityByIdSimulatorFilterRequestDto filter)
    {
        var domainFilter = new FactibilityFilter
        {
            InIdSimulator = filter.InIdSimulator,
            InIdTypeSimulator = filter.InIdTypeSimulator
        };

        var (feasibilities, totalRecords) = await factibilityRepository.GetFeasibilitiesBySimulatorIdAsync(domainFilter);
        return new PaginatedResponse<FactibilityList>
        {
            List = feasibilities,
            Pagination = new Pagination(totalRecords, filter.Page, filter.PageSize)
        };
    }

    public async Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request)
    {
        return await factibilityRepository.CreateFactibilityAsync(request);
    }
    public async Task<OperationResult> UpdateTicketFactibilityAsync(FactibilityUpdateTicket request)
    {
        return await factibilityRepository.UpdateTicketFactibilityAsync(request);
    }
    public async Task<OperationResult> UpdateFactibilityResponseGponAsync(FactibilityUpdateGpon request)
    {
        return await factibilityRepository.UpdateFactibilityResponseGponAsync(request);
    }
    public async Task<OperationResult> UpdateFactibilityResponseOpticoreAsync(FactibilityUpdateOpticore request)
    {
        return await factibilityRepository.UpdateFactibilityResponseOpticoreAsync(request);
    }
    public async Task<List<FactibilityListPending>> GetFeasibilitiesPending(FactibilityCreate request)
    {
        var (feasibilities, totalRecords) = await factibilityRepository.GetFeasibilitiesPending(request);
        return feasibilities;
    }
    public async Task<OperationResult> CreateForwardingFactibilityAsync(FactibilityForwardingRequestDto request)
    {
        return await factibilityRepository.CreateForwardingFactibilityAsync(request);
    }
}
