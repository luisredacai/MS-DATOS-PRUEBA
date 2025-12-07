using api.Application.DTO.MasivoProspectTemp;
using api.Application.DTO.Prospect;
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

    public async Task<PaginatedResponse<ProspectList>> GetMassProspectLoadHeaderAsync(MassProspectFilterRequestDto filter)
    {
        ProspectFilter domainFilter = new ProspectFilter
        {
            FechaInicio = filter.FechaInicio,
            FechaFinal = filter.FechaFinal,
            IdEstado = filter.IdEstado,
            Solicitud = filter.Solicitud,  
            Page = filter.Page??1,
            PageSize = filter.PageSize??10
        };

        (IEnumerable<ProspectList> prospect, int totalRecords) = await prospectRepository.GetMassProspectLoadHeaderAsync(domainFilter);
        List<ProspectList> feasList = prospect?.ToList() ?? new List<ProspectList>();
        return new PaginatedResponse<ProspectList>
        {
            List = feasList,
            Pagination = new Pagination(totalRecords, filter.Page??1, filter.PageSize??10)
        };
    }

    public async Task<PaginatedResponse<ProspectDetailList>> GetMassProspectLoadDetailAsync(MassProspectDetailFilterRequestDto filter)
    {
        ProspectDetailFilter domainFilter = new ProspectDetailFilter
        {
            IdCargaMasivaProspecto = filter.IdCargaMasivaProspecto,
            Page = filter.Page ?? 1,
            PageSize = filter.PageSize ?? 10
        };

        (IEnumerable<ProspectDetailList> prospect, int totalRecords) = await prospectRepository.GetMassProspectLoadDetailAsync(domainFilter);
        List<ProspectDetailList> feasList = prospect?.ToList() ?? new List<ProspectDetailList>();
        return new PaginatedResponse<ProspectDetailList>
        {
            List = feasList,
            Pagination = new Pagination(totalRecords, filter.Page ?? 1, filter.PageSize ?? 10)
        };
    }

    public async Task<OperationResult> UpdateMassProspectLoadHeaderStateAsync(ProspectUpdateState request)
    {
        return await prospectRepository.UpdateMassProspectLoadHeaderStateAsync(request);
    }

    public async Task<OperationResult> CreateMassProspectLoadHeaderAsync(ProspectHeaderCreate request)
    {
        ProspectHeaderCreate prospect = mapper.Map<ProspectHeaderCreate>(request);
        OperationResult result = await prospectRepository.CreateMassProspectLoadHeaderAsync(prospect);
        return result;
    }
}