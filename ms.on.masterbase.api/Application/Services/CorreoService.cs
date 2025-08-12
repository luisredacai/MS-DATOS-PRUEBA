using Domain.Entities;
using Application.DTO.Correo;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class CorreoService : ICorreoService
{
    private readonly ICorreoRepository correoRepository;
    private readonly IMapper mapper;

    public CorreoService(ICorreoRepository correoRepository, IMapper mapper)
    {
        this.correoRepository = correoRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<CorreoListResponseDto>> GetCorreosByContactoAsync(CorreoByContactoFilterRequestDto filter)
    {
        var domainFilter = new CorreoByContactoFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (correos, totalRecords) = await correoRepository.GetCorreosByContactoAsync(domainFilter);
        return new PaginatedResponse<CorreoListResponseDto>
        {
            List = correos,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateCorreoAsync(CorreoCreateRequestDto request)
    {
        return await correoRepository.CreateCorreoAsync(request);
    }

    public async Task<OperationResult> DeleteCorreoAsync(CorreoDeleteRequestDto request)
    {
        return await correoRepository.DeleteCorreoAsync(request);
    }
}