using domain.Entities;

namespace domain.RepositoriesInterfaces;
public interface IClientIntranetRepository
{
    Task<OperationResult> UpdateClientIntranetAsync(ClientIntranetUpdate request);
    Task<OperationResult> GuardarClientIntranetAsync(ClientIntranetGuardar request);
}

