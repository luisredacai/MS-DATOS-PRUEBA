using api.Application.DTO.Client;
using api.Application.Services;
using AutoMapper;
using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Repositories;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Utils;
using lib.on.middleware.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static infrastructure.Utils.StoredProcedureNames;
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

    public async Task<OperationResult> CreatePhoneContactCrmAsync(PhoneContactCrmCreate request)
    {
        PhoneContactCrmCreate clientcrm = mapper.Map<PhoneContactCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreatePhoneContactCrmAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> CreateClientCallCrmAsync(ClientCallCrmCreate request)
    {
        ClientCallCrmCreate clientcrm = mapper.Map<ClientCallCrmCreate>(request);
        OperationResult result = await clientcrmRepository.CreateClientCallCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> UpdateClientCallCrmAsync(ClientCallUpdate request)
    {
        ClientCallUpdate clientcrm = mapper.Map<ClientCallUpdate>(request);
        OperationResult result = await clientcrmRepository.UpdateClientCallCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteCorreoClientCrmAsync(ClientCorreoCrmDelete request)
    {
        ClientCorreoCrmDelete clientcrm = mapper.Map<ClientCorreoCrmDelete>(request);
        OperationResult result = await clientcrmRepository.DeleteCorreoClientCrmAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> DeletePhoneClientCrmAsync(ClientPhoneCrmDelete request)
    {
        ClientPhoneCrmDelete clientcrm = mapper.Map<ClientPhoneCrmDelete>(request);
        OperationResult result = await clientcrmRepository.DeletePhoneClientCrmAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> GuardarClientePorUsuarioCrmAsync(ClientCrmGuardarClientePorUsuario request)
    {
        ClientCrmGuardarClientePorUsuario clientcrm = mapper.Map<ClientCrmGuardarClientePorUsuario>(request);
        OperationResult result = await clientcrmRepository.GuardarClientePorUsuarioCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> GuardarClienteUsuarioCrmAsync(ClientCrmGuardarClienteUsuario request)
    {
        ClientCrmGuardarClienteUsuario clientcrm = mapper.Map<ClientCrmGuardarClienteUsuario>(request);
        OperationResult result = await clientcrmRepository.GuardarClienteUsuarioCrmAsync(clientcrm);
        return result;
    }

    public async Task<OperationResult> UpdateEstadoReunionPorClienteCrmAsync(ClientCrmUpdateEstadoReunionPorCliente request)
    {
        ClientCrmUpdateEstadoReunionPorCliente clientcrm = mapper.Map<ClientCrmUpdateEstadoReunionPorCliente>(request);
        OperationResult result = await clientcrmRepository.UpdateEstadoReunionPorClienteCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteReunionClienteCrmAsync(ClientCrmDeleteReunionCliente request)
    {
        ClientCrmDeleteReunionCliente clientcrm = mapper.Map<ClientCrmDeleteReunionCliente>(request);
        OperationResult result = await clientcrmRepository.DeleteReunionClienteCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteLlamadaClienteCrmAsync(ClientCrmDeleteLlamadaCliente request)
    {
        ClientCrmDeleteLlamadaCliente clientcrm = mapper.Map<ClientCrmDeleteLlamadaCliente>(request);
        OperationResult result = await clientcrmRepository.DeleteLlamadaClienteCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteCorreoContactoCrmAsync(ClientCrmDeleteCorreoContacto request)
    {
        ClientCrmDeleteCorreoContacto clientcrm = mapper.Map<ClientCrmDeleteCorreoContacto>(request);
        OperationResult result = await clientcrmRepository.DeleteCorreoContactoCrmAsync(clientcrm);
        return result;
    }
    public async Task<ClientCrmGetCorreoContacto_Respuesta> GetCorreoContactoCrmAsync(ClientCrmGetCorreoContacto request)
    {
        ClientCrmGetCorreoContacto clientcrm = mapper.Map<ClientCrmGetCorreoContacto>(request);
        ClientCrmGetCorreoContacto_Respuesta result = await clientcrmRepository.GetCorreoContactoCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteTelefonoContactoCrmAsync(ClientCrmDeleteTelefonoContacto request)
    {
        ClientCrmDeleteTelefonoContacto clientcrm = mapper.Map<ClientCrmDeleteTelefonoContacto>(request);
        OperationResult result = await clientcrmRepository.DeleteTelefonoContactoCrmAsync(clientcrm);
        return result;
    }
    public async Task<OperationResult> DeleteDireccionClienteCrmAsync(ClientCrmDeleteDireccionCliente request)
    {
        ClientCrmDeleteDireccionCliente clientcrm = mapper.Map<ClientCrmDeleteDireccionCliente>(request);
        OperationResult result = await clientcrmRepository.DeleteDireccionClienteCrmAsync(clientcrm);
        return result;
    }
    public async Task<ClientCrmGetCorreoPorIdContacto_Respuesta> GetCorreoPorIdContactoCrmAsync(ClientCrmGetCorreoPorIdContacto request)
    {
        ClientCrmGetCorreoPorIdContacto clientcrm = mapper.Map<ClientCrmGetCorreoPorIdContacto>(request);
        ClientCrmGetCorreoPorIdContacto_Respuesta result = await clientcrmRepository.GetCorreoPorIdContactoCrmAsync(clientcrm);
        return result;
    }
}
