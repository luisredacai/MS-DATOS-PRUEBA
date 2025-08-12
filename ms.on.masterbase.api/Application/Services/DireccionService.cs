using Domain.Entities;
using Application.DTO.Direccion;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository direccionRepository;
    private readonly IMapper mapper;

    public DireccionService(IDireccionRepository direccionRepository, IMapper mapper)
    {
        this.direccionRepository = direccionRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<DireccionListResponseDto>> GetDireccionesListAsync(DireccionFilterRequestDto filter)
    {
        var domainFilter = new DireccionFilter
        {
            numeroDocumento = filter.numeroDocumento,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (direcciones, totalRecords) = await direccionRepository.GetDireccionesListAsync(domainFilter);
        return new PaginatedResponse<DireccionListResponseDto>
        {
            List = direcciones,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<DireccionByIdListResponseDto>> GetDireccionesByIdAsync(DireccionByIdFilterRequestDto filter)
    {
        var domainFilter = new DireccionByIdFilter
        {
            idDireccion = filter.idDireccion,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (direcciones, totalRecords) = await direccionRepository.GetDireccionesByIdAsync(domainFilter);
        return new PaginatedResponse<DireccionByIdListResponseDto>
        {
            List = direcciones,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateDireccionAsync(DireccionCreateRequestDto request)
    {
        return await direccionRepository.CreateDireccionAsync(request);
    }

    public async Task<OperationResult> UpdateDireccionAsync(DireccionUpdateRequestDto request)
    {
        return await direccionRepository.UpdateDireccionAsync(request);
    }

    public async Task<OperationResult> DeleteDireccionAsync(DireccionDeleteRequestDto request)
    {
        return await direccionRepository.DeleteDireccionAsync(request);
    }
}
