using AutoMapper;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;
public class ClientIntranetService : IClientIntranetService
{
    private readonly IClientIntranetRepository clientintranetRepository;
    private readonly IMapper mapper;
    public ClientIntranetService(IClientIntranetRepository clientintranetRepository, IMapper mapper)
    {
        this.clientintranetRepository = clientintranetRepository;
        this.mapper = mapper;
    }
    
    public async Task<ClientCrmGetRespuesta> GetClientIntranetAsync(ClientConsult request)
    {
        ClientConsult clientIntranet = mapper.Map<ClientConsult>(request);
        ClientCrmGetRespuesta result = await clientintranetRepository.GetClientIntranetAsync(clientIntranet);
        return result;
    }

    public async Task<DireccionGetRespuesta> GetDireccionIntranetAsync(DireccionConsult request)
    {    
        DireccionConsult clientIntranet = mapper.Map<DireccionConsult>(request);
        DireccionGetRespuesta result = await clientintranetRepository.GetDireccionIntranetAsync(clientIntranet);
        return result;
    }
    public async Task<OperationResult> UpdateClientIntranetAsync(ClientIntranetUpdate request)
    {
        ClientIntranetUpdate clientIntranet = mapper.Map<ClientIntranetUpdate>(request);
        OperationResult result = await clientintranetRepository.UpdateClientIntranetAsync(clientIntranet);
        return result;
    }
    public async Task<OperationResult>GuardarClientIntranetAsync(ClientIntranetGuardar request)
    {
        ClientIntranetGuardar clientIntranet = mapper.Map<ClientIntranetGuardar>(request);
        OperationResult result = await clientintranetRepository.GuardarClientIntranetAsync(clientIntranet);
        return result;
    }

    public async Task<OperationResult> KeepAddressIntranetAsync(KeepAddressUpdate request)
    {
        KeepAddressUpdate clientIntranet = mapper.Map<KeepAddressUpdate>(request);
        OperationResult result = await clientintranetRepository.KeepAddressIntranetAsync(clientIntranet);
        return result;
    }

    public async Task<OperationResult> KeepContactIntranetAsync(KeepContactCreate request)
    {
        KeepContactCreate clientIntranet = mapper.Map<KeepContactCreate>(request);
        OperationResult result = await clientintranetRepository.KeepContactIntranetAsync(clientIntranet);
        return result;
    }

    public async Task<OperationResult> InsertProductIntranetAsync(ProductInsert request)
    {
        ProductInsert clientIntranet = mapper.Map<ProductInsert>(request);
        OperationResult result = await clientintranetRepository.InsertProductIntranetAsync(clientIntranet);
        return result;
    }
}
