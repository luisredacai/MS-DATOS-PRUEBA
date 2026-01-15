using domain.Entities;

namespace domain.RepositoriesInterfaces;
public interface IClientIntranetRepository
{
    Task<OperationResult> UpdateClientIntranetAsync(ClientIntranetUpdate request);
    Task<OperationResult> GuardarClientIntranetAsync(ClientIntranetGuardar request);
    Task<OperationResult> KeepAddressIntranetAsync(KeepAddressUpdate request);
    Task<OperationResult> KeepContactIntranetAsync(KeepContactCreate request);
    Task<OperationResult> InsertProductIntranetAsync(ProductInsert request);
    Task<ClientCrmGetRespuesta> GetClientIntranetAsync(ClientConsult request);
    Task<DireccionGetRespuesta> GetDireccionIntranetAsync(DireccionConsult request);
}

