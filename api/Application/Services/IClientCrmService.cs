using domain.Entities;

namespace api.Application.Services;
public interface IClientCrmService
{
    Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request);
    Task<OperationResult> CreateClientCorreoCrmAsync(ClientCorreoCrmCreate request);
    Task<OperationResult> CreateClientPhoneCrmAsync(ClientPhoneCrmCreate request);
    Task<OperationResult> CreateClientMeetingCrmAsync(ClientMeetingCrmCreate request);
    Task<OperationResult> UpdateClientCrmAsync(ClientCrmUpdate request);
    Task<OperationResult> UpdateClientMeetingCrmAsync(ClientMeetingCrmUpdate request);
    Task<OperationResult> UpdateClientAddressCrmAsync(ClientAddressUpdate request);
    Task<OperationResult> CreateClientAddressCrmAsync(ClientAddressCreate request);
    Task<OperationResult> CreateClientContactCrmAsync(ClientContactCrmCreate request);
    Task<OperationResult> CreateCorreoContactCrmAsync(CorreoContactCrmCreate request);
}

