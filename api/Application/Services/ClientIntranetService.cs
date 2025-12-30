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

    public async Task<OperationResult> UpdateClientIntranetAsync(ClientIntranetUpdate request)
    {
        ClientIntranetUpdate clientcrm = mapper.Map<ClientIntranetUpdate>(request);
        OperationResult result = await clientintranetRepository.UpdateClientIntranetAsync(clientcrm);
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
        KeepAddressUpdate clientcrm = mapper.Map<KeepAddressUpdate>(request);
        OperationResult result = await clientintranetRepository.KeepAddressIntranetAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> KeepContactIntranetAsync(KeepContactCreate request)
    {
        KeepContactCreate clientcrm = mapper.Map<KeepContactCreate>(request);
        OperationResult result = await clientintranetRepository.KeepContactIntranetAsync(clientcrm);
        return result;
    }
}
