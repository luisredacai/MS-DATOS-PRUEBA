using Domain.Entities;
using Application.DTO.Telefono;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class TelefonoService : ITelefonoService
{
    private readonly ITelefonoRepository telefonoRepository;
    private readonly IMapper mapper;

    public TelefonoService(ITelefonoRepository telefonoRepository, IMapper mapper)
    {
        this.telefonoRepository = telefonoRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<TelefonoListResponseDto>> GetTelefonosByContactoAsync(TelefonoByContactoFilterRequestDto filter)
    {
        var domainFilter = new TelefonoByContactoFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (telefonos, totalRecords) = await telefonoRepository.GetTelefonosByContactoAsync(domainFilter);
        return new PaginatedResponse<TelefonoListResponseDto>
        {
            List = telefonos,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateTelefonoAsync(TelefonoCreateRequestDto request)
    {
        return await telefonoRepository.CreateTelefonoAsync(request);
    }

    public async Task<OperationResult> DeleteTelefonoAsync(TelefonoDeleteRequestDto request)
    {
        return await telefonoRepository.DeleteTelefonoAsync(request);
    }
}