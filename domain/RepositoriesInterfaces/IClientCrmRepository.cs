using domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.RepositoriesInterfaces;
public interface IClientCrmRepository
{
    Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request);
    Task<OperationResult> CreateClientCorreoCrmAsync(ClientCorreoCrmCreate request);
    Task<OperationResult> CreateClientPhoneCrmAsync(ClientPhoneCrmCreate request);
    Task<OperationResult> CreateClientMeetingCrmAsync(ClientMeetingCrmCreate request);
    Task<OperationResult> UpdateClientCrmAsync(ClientCrmUpdate request);
    Task<OperationResult> UpdateClientMeetingCrmAsync(ClientMeetingCrmUpdate request);
    Task<OperationResult> UpdateClientAddressCrmAsync(ClientAddressUpdate request);
    Task<OperationResult> CreateClientAddressCrmAsync(ClientAddressCreate request);
    Task<OperationResult> CreateClientContactCrmAsync(ClientContactCrmCreate request);
    Task<OperationResult> CreateCorreoContactCrmAsync(CorreoContactCrmCreate request);
    Task<OperationResult> CreatePhoneContactCrmAsync(PhoneContactCrmCreate request);
    Task<OperationResult> CreateClientCallCrmAsync(ClientCallCrmCreate request);
    Task<OperationResult> UpdateClientCallCrmAsync(ClientCallUpdate request);
    Task<OperationResult> DeleteCorreoClientCrmAsync(ClientCorreoCrmDelete request);
    Task<OperationResult> DeletePhoneClientCrmAsync(ClientPhoneCrmDelete request);
    Task<OperationResult> GuardarClientePorUsuarioCrmAsync(ClientCrmGuardarClientePorUsuario request);
    Task<OperationResult> GuardarClienteUsuarioCrmAsync(ClientCrmGuardarClienteUsuario request);
    Task<OperationResult> UpdateEstadoReunionPorClienteCrmAsync(ClientCrmUpdateEstadoReunionPorCliente request);
    Task<OperationResult> DeleteReunionClienteCrmAsync(ClientCrmDeleteReunionCliente request);
    Task<OperationResult> DeleteLlamadaClienteCrmAsync(ClientCrmDeleteLlamadaCliente request);
    Task<OperationResult> DeleteCorreoContactoCrmAsync(ClientCrmDeleteCorreoContacto request);
    Task<ClientCrmGetCorreoContacto_Respuesta> GetCorreoContactoCrmAsync(ClientCrmGetCorreoContacto request);
    Task<OperationResult> DeleteTelefonoContactoCrmAsync(ClientCrmDeleteTelefonoContacto request);
    Task<OperationResult> DeleteDireccionClienteCrmAsync(ClientCrmDeleteDireccionCliente request);
    Task<ClientCrmGetCorreoPorIdContacto_Respuesta> GetCorreoPorIdContactoCrmAsync(ClientCrmGetCorreoPorIdContacto request);
}

