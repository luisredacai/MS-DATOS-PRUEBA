using Domain.Entities;
using Application.DTO.Correo;
using lib.on.middleware.Models;

namespace Application.Services;

public interface ICorreoService
{
    Task<PaginatedResponse<CorreoListResponseDto>> GetCorreosByContactoAsync(CorreoByContactoFilterRequestDto filter);
    Task<OperationResult> CreateCorreoAsync(CorreoCreateRequestDto request);
    Task<OperationResult> DeleteCorreoAsync(CorreoDeleteRequestDto request);
}