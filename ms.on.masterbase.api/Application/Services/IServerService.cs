using Application.DTO.Server;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IServerService
{
    Task<PaginatedResponse<ServerItemListResponseDto>> GetServersListAsync(ServerFilterRequestDto filter);
    Task<ServerItemListResponseDto?> GetServerByIdAsync(int id);
    Task<ServerItemListResponseDto> CreateServerAsync(ServerRequestDto request);
    Task<ServerItemListResponseDto> UpdateServerAsync(int id, ServerRequestDto request);
    Task<ServerItemListResponseDto> DeleteServerAsync(int id);
} 