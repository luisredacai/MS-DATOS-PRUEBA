using api.Application.DTO.Client;
using domain.Entities;
using lib.on.middleware.Models;

namespace api.Application.Services;

public interface IClientService
{
    Task<PaginatedResponse<ClientDetailListResponseDto>> GetClientsListAsync(ClientFilterRequestDto filter);
    Task<OperationResult> CreateClientAsync(ClientRequestDto request);
    Task<ClientDetailListResponseDto?> GetClientByIdAsync(ClientFilterRequestDto filter);
    Task<OperationResult> UpdateClientAsync(ClientUpdateRequestDto request);
    Task<ClientItemListResponseDto> DeleteClientAsync(int id);
    Task<ClientDetailListResponseDto?> GetClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<ClientValidation?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<OperationResult> UpdatePotentialClientAsync(PotentialClientUpdateRequestDto request);
    Task<PaginatedResponse<CustomerProspectResponseDto>> GetCustomerProspectAsync(CustomerProspectRequestDto request);
    Task<OperationResult> UpdateClientTypeAsync(UpdateClientTypeRequestDto request);
    Task<FiscalInformation?> GetFiscalInformationAsync(string numeroDocumento);
}
