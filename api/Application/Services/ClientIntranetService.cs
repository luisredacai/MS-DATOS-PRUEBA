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

    public async Task<OperationResult> CreateClientIntranetAsync(ClientCrmCreate request)
    {
        ClientCrmCreate clientcrm = mapper.Map<ClientCrmCreate>(request);
        OperationResult result = await clientintranetRepository.CreateClientIntranetAsync(clientcrm);
        return result;
    }

 
}
