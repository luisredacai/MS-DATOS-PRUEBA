using AutoMapper;
using Application.DTO.Server;
using Domain.Interfaces;
using Domain.Entities;
using ms.on.domain.ServicesDomain;
using lib.on.middleware.Models;
using lib.on.middleware.Exceptions;

namespace Application.Services;

public class ServerService : IServerService
{
    private readonly IServiceRepository serviceRepository;
    private readonly ICurrentUserService currentUserService;
    private readonly IMapper mapper;

    public ServerService(
        IServiceRepository serviceRepository, 
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        this.serviceRepository = serviceRepository;
        this.currentUserService = currentUserService;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<ServerItemListResponseDto>> GetServersListAsync(ServerFilterRequestDto filter)
    {
        try
        {
            ServerFilter domainFilter = mapper.Map<ServerFilter>(filter);
            (List<Server> servers, int totalRecords) = await serviceRepository.GetServersListAsync(domainFilter);
            List<ServerItemListResponseDto> serverDtos = mapper.Map<List<ServerItemListResponseDto>>(servers);

            return new PaginatedResponse<ServerItemListResponseDto>
            {
                List = serverDtos,
                Pagination = new Pagination(totalRecords, filter.Page, filter.PageSize)
            };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<ServerItemListResponseDto?> GetServerByIdAsync(int id)
    {
        try
        {
            Server? server = await serviceRepository.GetServerByIdAsync(id);            
            return mapper.Map<ServerItemListResponseDto>(server);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<ServerItemListResponseDto> CreateServerAsync(ServerRequestDto request)
    {
        try
        {
            await ValidateBusinessRulesForCreateAsync(request);

            Server server = mapper.Map<Server>(request);
            server.CreatedBy = currentUserService.Username;
            server.UpdatedBy = currentUserService.Username;

            Server createdServer = await serviceRepository.CreateServerAsync(server);

            return mapper.Map<ServerItemListResponseDto>(createdServer); ;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<ServerItemListResponseDto> UpdateServerAsync(int id, ServerRequestDto request)
    {
        try
        {
            Server? existingServer = await serviceRepository.GetServerByIdAsync(id);
            if (existingServer == null)
            {
                throw new KeyNotFoundException($"Server with ID {id} not found");
            }

            await ValidateBusinessRulesForUpdateAsync(id, request);

            Server server = mapper.Map<Server>(request);
            server.Id = id;
            server.CreatedAt = existingServer.CreatedAt;
            server.CreatedBy = existingServer.CreatedBy;
            server.UpdatedBy = currentUserService.Username;

            Server updatedServer = await serviceRepository.UpdateServerAsync(server);
            ServerItemListResponseDto result = mapper.Map<ServerItemListResponseDto>(updatedServer);

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<ServerItemListResponseDto> DeleteServerAsync(int id)
    {
        try
        {
            Server? server = await serviceRepository.GetServerByIdAsync(id);
            
            if (server == null)
            {
                throw new KeyNotFoundException($"Server with ID {id} not found");
            }

            await serviceRepository.DeleteServerAsync(id, currentUserService.Username);
            ServerItemListResponseDto result = mapper.Map<ServerItemListResponseDto>(server);

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private async Task ValidateBusinessRulesForCreateAsync(ServerRequestDto request)
    {
        if (await serviceRepository.ExistsServerByNameAsync(request.Name))
        {
            throw new BusinessRuleException($"Server with name '{request.Name}' already exists");
        }

        if (await serviceRepository.ExistsServerByIpAsync(request.IpAddress))
        {
            throw new BusinessRuleException($"Server with IP '{request.IpAddress}' already exists");
        }
    }

    private async Task ValidateBusinessRulesForUpdateAsync(int serverId, ServerRequestDto request)
    {
        if (await serviceRepository.ExistsServerByNameAsync(request.Name, serverId))
        {
            throw new BusinessRuleException($"Another server with name '{request.Name}' already exists");
        }

        if (await serviceRepository.ExistsServerByIpAsync(request.IpAddress, serverId))
        {
            throw new BusinessRuleException($"Another server with IP '{request.IpAddress}' already exists");
        }
    }
} 