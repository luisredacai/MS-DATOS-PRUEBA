using Domain.Entities;
using Application.DTO.Telefono;
using lib.on.middleware.Models;

namespace Application.Services;

public interface ITelefonoService
{
    Task<PaginatedResponse<TelefonoListResponseDto>> GetTelefonosByContactoAsync(TelefonoByContactoFilterRequestDto filter);
    Task<OperationResult> CreateTelefonoAsync(TelefonoCreateRequestDto request);
    Task<OperationResult> DeleteTelefonoAsync(TelefonoDeleteRequestDto request);
}