using domain.Entities;

namespace api.Application.Services;
public interface IClientIntranetService
{
    Task<OperationResult> CreateClientIntranetAsync(ClientCrmCreate request);
    Task<OperationResult> GuardarClientIntranetAsync(ClientIntranetGuardar request);

}
