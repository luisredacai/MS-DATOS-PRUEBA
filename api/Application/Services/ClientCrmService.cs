using api.Application.DTO.Client;
using api.Application.Services;
using AutoMapper;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Repositories;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace api.Application.Services;
public class ClientCrmService : IClientCrmService
{
    private readonly IClientCrmRepository clientcrmRepository;
    private readonly IMapper mapper;
    public ClientCrmService(IClientCrmRepository clientcrmRepository, IMapper mapper)
    {
        this.clientcrmRepository = clientcrmRepository;
        this.mapper = mapper;
    }

    public async Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request)
    {
        ClientCrmCreate clientcrm = mapper.Map<ClientCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientCrmAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> CreateClientCorreoCrmAsync(ClientCorreoCrmCreate request)
    {
        ClientCorreoCrmCreate clientcrm = mapper.Map<ClientCorreoCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientCorreoCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> CreateClientPhoneCrmAsync(ClientPhoneCrmCreate request)
    {
        ClientPhoneCrmCreate clientcrm = mapper.Map<ClientPhoneCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientPhoneCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> CreateClientMeetingCrmAsync(ClientMeetingCrmCreate request)
    {
        ClientMeetingCrmCreate clientcrm = mapper.Map<ClientMeetingCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientMeetingCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> UpdateClientCrmAsync(ClientCrmUpdate request)
    {
        return await clientcrmRepository.UpdateClientCrmAsync(request);
    }
    public async Task<OperationResult> UpdateClientMeetingCrmAsync(ClientMeetingCrmUpdate request)
    {
        return await clientcrmRepository.UpdateClientMeetingCrmAsync(request);
    }
    public async Task<OperationResult> UpdateClientAddressCrmAsync(ClientAddressUpdate request)
    {
        return await clientcrmRepository.UpdateClientAddressCrmAsync(request);
    }
    public async Task<OperationResult> CreateClientAddressCrmAsync(ClientAddressCreate request)
    {
        ClientAddressCreate clientcrm = mapper.Map<ClientAddressCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientAddressCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> CreateClientContactCrmAsync(ClientContactCrmCreate request)
    {
        ClientContactCrmCreate clientcrm = mapper.Map<ClientContactCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientContactCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> CreateCorreoContactCrmAsync(CorreoContactCrmCreate request)
    {
        CorreoContactCrmCreate clientcrm = mapper.Map<CorreoContactCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateCorreoContactCrmAsync(clientcrm);
        return result;
    }
}