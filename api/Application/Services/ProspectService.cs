using api.Application.DTO.Factibility;
using AutoMapper;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Repositories;
using lib.on.middleware.Models;

namespace api.Application.Services;

public class ProspectService: IProspectService
{
    private readonly IProspectRepository prospectRepository;
    private readonly IMapper mapper;

    public ProspectService(IProspectRepository prospectRepository, IMapper mapper)
    {
        this.prospectRepository = prospectRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<ProspectList>> GetMassProspectLoadHeaderAsync(FactibilityByIdSimulatorFilterRequestDto filter)
    {
        ProspectFilter domainFilter = new ProspectFilter
        {
            InIdSimulator = filter.InIdSimulator,
            InIdTypeSimulator = filter.InIdTypeSimulator
        };

        (IEnumerable<ProspectList> feasibilities, int totalRecords) = await prospectRepository.GetFeasibilitiesBySimulatorIdAsync(domainFilter);
        List<ProspectList> feasList = feasibilities?.ToList() ?? new List<ProspectList>();
        return new PaginatedResponse<ProspectList>
        {
            List = feasList,
            Pagination = new Pagination(totalRecords, filter.Page, filter.PageSize)
        };
    }

}

