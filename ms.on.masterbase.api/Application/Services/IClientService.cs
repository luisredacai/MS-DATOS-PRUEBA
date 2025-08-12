using Application.DTO.Client;
using Domain.Entities;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IClientService
{
    Task<PaginatedResponse<ClientDetailListResponseDto>> GetClientsListAsync(ClientFilterRequestDto filter);
    Task<OperationResult> CreateClientAsync(ClientRequestDto request);
    Task<ClientItemListResponseDto?> GetClientByIdAsync(int id);
    Task<OperationResult> UpdateClientAsync(ClientUpdateRequestDto request);
    Task<ClientItemListResponseDto> DeleteClientAsync(int id);
    Task<ClientDetailListResponseDto?> GetClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<ClientValidationResponseDto?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<OperationResult> UpdatePotentialClientAsync(PotentialClientUpdateRequestDto request);
}
