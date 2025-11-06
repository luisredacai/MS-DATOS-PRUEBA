using lib.on.middleware.Models;
using AutoMapper;
using api.Application.DTO.Client;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository clientRepository;
    private readonly IMapper mapper;

    public ClientService(IClientRepository clientRepository, IMapper mapper)
    {
        this.clientRepository = clientRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<ClientDetailListResponseDto>> GetClientsListAsync(ClientFilterRequestDto filter)
    {
        ClientFilter domainFilter = new ClientFilter
        {
            NumeroDocumento = filter.NumeroDocumento,
            RazonSocial = filter.RazonSocial,
            IdTerritorio = filter.IdTerritorio,
            IdEstadoCliente = filter.IdEstadoCliente,
            IdTipoCliente = filter.IdTipoCliente,
            IdUsuario = filter.IdUsuario,
            Page = filter.Page,
            Size = filter.Size,
            CorreoUsuario = filter.CorreoUsuario,
        };
        (IEnumerable<ClientDetail> clients, int totalRecords) = await clientRepository.GetClientsListAsync(domainFilter);
        List<ClientDetail> clientList = clients?.ToList() ?? new List<ClientDetail>();
        List<ClientDetailListResponseDto> clientDtos = mapper.Map<List<ClientDetailListResponseDto>>(clientList);
        return new PaginatedResponse<ClientDetailListResponseDto>
        {
            List = clientDtos,
            Pagination = new Pagination(totalRecords, filter.Page, filter.Size)
        };
    }

    public async Task<OperationResult> CreateClientAsync(ClientRequestDto request)
    {
        Client client = mapper.Map<Client>(request);
        OperationResult result = await clientRepository.CreateClientAsync(client);
        return result;
    }

    public async Task<ClientDetailListResponseDto?> GetClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        // Primero buscamos el cliente usando el filtro
        ClientFilter domainFilter = new ClientFilter
        {
            NumeroDocumento = numeroDocumento,
            Page = 1,
            Size = 1
        };

        (IEnumerable<ClientDetail> clients, int _) = await clientRepository.GetClientsListAsync(domainFilter);
        ClientDetail? client = clients?.FirstOrDefault();

        if (client == null)
            return null;

        // Ahora obtenemos los detalles usando el idCliente
        ClientFilter domainFilter2 = new ClientFilter
        {
            IdCliente = client.IdCliente,
            Page = 1,
            Size = 1
        };
        ClientDetail? clientDetail = await clientRepository.GetClientByIdAsync(domainFilter2);
        return clientDetail == null ? null : mapper.Map<ClientDetailListResponseDto>(clientDetail);
    }

    public async Task<ClientDetailListResponseDto?> GetClientByIdAsync(ClientFilterRequestDto filter)
    {
        ClientFilter domainFilter = new ClientFilter
        {
            IdCliente = filter.IdCliente,
            Page = 1,
            Size = 1
        };

        ClientDetail? clientDetail = await clientRepository.GetClientByIdAsync(domainFilter);
        return clientDetail == null ? null : mapper.Map<ClientDetailListResponseDto>(clientDetail);
    }

    public async Task<OperationResult> UpdateClientAsync(ClientUpdateRequestDto request)
    {
        Client client = mapper.Map<Client>(request);
        OperationResult result = await clientRepository.UpdateClientAsync(client);
        return result;
    }

    public Task<ClientItemListResponseDto> DeleteClientAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<ClientValidation?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        return await clientRepository.ValidateClientByNumeroDocumentoAsync(numeroDocumento);
    }

    public async Task<OperationResult> UpdatePotentialClientAsync(PotentialClientUpdateRequestDto request)
    {
        return await clientRepository.UpdatePotentialClientAsync(request.idEstadoCliente, request.usuarioModificacion, request.numeroDocumento);
    }
}
