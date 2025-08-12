using Domain.Entities;
using Application.DTO.Direccion;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IDireccionService
{
    Task<PaginatedResponse<DireccionListResponseDto>> GetDireccionesListAsync(DireccionFilterRequestDto filter);
    Task<PaginatedResponse<DireccionByIdListResponseDto>> GetDireccionesByIdAsync(DireccionByIdFilterRequestDto filter);
    Task<OperationResult> CreateDireccionAsync(DireccionCreateRequestDto request);
    Task<OperationResult> UpdateDireccionAsync(DireccionUpdateRequestDto request);
    Task<OperationResult> DeleteDireccionAsync(DireccionDeleteRequestDto request);
}
