using domain.Entities;

namespace domain.RepositoriesInterfaces;
public interface IClientIntranetRepository
{
    Task<OperationResult> CreateClientIntranetAsync(ClientCrmCreate request);
    Task<OperationResult> GuardarClientIntranetAsync(ClientIntranetGuardar request);
}

