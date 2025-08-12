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
            Page = filter.Page,
            PageSize = filter.PageSize
        };
        var (clients, totalRecords) = await clientRepository.GetClientsListAsync(domainFilter);
        var clientDtos = mapper.Map<List<ClientDetailListResponseDto>>(clients);
        return new PaginatedResponse<ClientDetailListResponseDto>
        {
            List = clientDtos,
            Pagination = new Pagination(totalRecords, filter.Page, filter.PageSize)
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
        var clientDetail = await clientRepository.GetClientByNumeroDocumentoAsync(numeroDocumento);
        return clientDetail == null ? null : mapper.Map<ClientDetailListResponseDto>(clientDetail);
    }

    public Task<ClientItemListResponseDto?> GetClientByIdAsync(int id)
    {
        throw new NotImplementedException();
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

    public async Task<ClientValidationResponseDto?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        return await clientRepository.ValidateClientByNumeroDocumentoAsync(numeroDocumento);
    }

    public async Task<OperationResult> UpdatePotentialClientAsync(PotentialClientUpdateRequestDto request)
    {
        return await clientRepository.UpdatePotentialClientAsync(request.idEstadoCliente, request.usuarioModificacion, request.numeroDocumento);
    }
}
