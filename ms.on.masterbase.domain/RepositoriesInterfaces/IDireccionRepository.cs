using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IDireccionRepository
{
    Task<(List<DireccionListResponseDto> direcciones, int totalRecords)> GetDireccionesListAsync(DireccionFilter filter);
    Task<(List<DireccionByIdListResponseDto> direcciones, int totalRecords)> GetDireccionesByIdAsync(DireccionByIdFilter filter);
    Task<OperationResult> CreateDireccionAsync(DireccionCreateRequestDto request);
    Task<OperationResult> UpdateDireccionAsync(DireccionUpdateRequestDto request);
    Task<OperationResult> DeleteDireccionAsync(DireccionDeleteRequestDto request);
}
