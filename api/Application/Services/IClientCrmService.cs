using domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace api.Application.Services;
public interface IClientCrmService
{
    Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request);
    Task<OperationResult> CreateClientCorreoCrmAsync(ClientCorreoCrmCreate request);
    Task<OperationResult> CreateClientPhoneCrmAsync(ClientPhoneCrmCreate request);
    Task<OperationResult> CreateClientMeetingCrmAsync(ClientMeetingCrmCreate request);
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

