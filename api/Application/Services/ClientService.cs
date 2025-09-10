using Application.DTO.Client;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using AutoMapper;

namespace Application.Services;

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
        var domainFilter = new ClientFilter
        {
            numeroDocumento = filter.numeroDocumento,
            razonSocial = filter.razonSocial,
            idTerritorio = filter.idTerritorio,
            idEstadoCliente = filter.idEstadoCliente,
            idTipoCliente = filter.idTipoCliente,
            idUsuario = filter.idUsuario,
            page = filter.page,
            size = filter.size,
            correoUsuario = filter.correoUsuario,
        };
        var (clients, totalRecords) = await clientRepository.GetClientsListAsync(domainFilter);
        var clientDtos = mapper.Map<List<ClientDetailListResponseDto>>(clients);
        return new PaginatedResponse<ClientDetailListResponseDto>
        {
            List = clientDtos,
            Pagination = new Pagination(totalRecords, filter.page, filter.size)
        };
    }

    public async Task<OperationResult> CreateClientAsync(ClientRequestDto request)
    {
        var client = mapper.Map<Client>(request);
        var result = await clientRepository.CreateClientAsync(client);
        return result;
    }

    public async Task<ClientDetailListResponseDto?> GetClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        // Primero buscamos el cliente usando el filtro
        var domainFilter = new ClientFilter
        {
            numeroDocumento = numeroDocumento,
            page = 1,
            size = 1
        };

        var (clients, _) = await clientRepository.GetClientsListAsync(domainFilter);
        var client = clients.FirstOrDefault();

        if (client == null)
            return null;

        // Ahora obtenemos los detalles usando el idCliente
        var domainFilter2 = new ClientFilter
        {
            idCliente = client.idCliente,
            page = 1,
            size = 1
        };
        var clientDetail = await clientRepository.GetClientByIdAsync(domainFilter2);
        return clientDetail == null ? null : mapper.Map<ClientDetailListResponseDto>(clientDetail);
    }

    public async Task<ClientDetailListResponseDto?> GetClientByIdAsync(ClientFilterRequestDto filter)
    {
        var domainFilter = new ClientFilter
        {
            idCliente = filter.idCliente,
            page = 1,
            size = 1
        };

        var clientDetail = await clientRepository.GetClientByIdAsync(domainFilter);
        return clientDetail == null ? null : mapper.Map<ClientDetailListResponseDto>(clientDetail);
    }

    public async Task<OperationResult> UpdateClientAsync(ClientUpdateRequestDto request)
    {
        var client = mapper.Map<Client>(request);
        var result = await clientRepository.UpdateClientAsync(client);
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
