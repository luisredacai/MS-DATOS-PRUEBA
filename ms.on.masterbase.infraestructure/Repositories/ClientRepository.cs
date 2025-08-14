using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using Infrastructure.Exceptions;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private const string StoredProcedureName = "usp_cliente";
    private const int GetClientsIndex = 10;
    private const int GetClientByDocumentIndex = 20;
    private const int CreateClientIndex = 30;
    private const int UpdateClientIndex = 40;
    private const int ValidateClientIndex = 50;
    private const int UpdatePotentialClientIndex = 60;

    private readonly IDapperWrapper dapperWrapper;

    public ClientRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(List<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(
            filter.numeroDocumento ?? "",
            filter.razonSocial ?? "",
            filter.idTerritorio?.ToString() ?? "",
            filter.idEstadoCliente?.ToString() ?? "",
            filter.idTipoCliente?.ToString() ?? "",
            filter.idUsuario?.ToString() ?? "",
            filter.Page,
            filter.PageSize
        );

        var parameters = new { parametros, indice = GetClientsIndex };

        try
        {
            (IEnumerable<ClientDetail> clients, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ClientDetail, int>(StoredProcedureName, parameters);

            return (clients?.ToList() ?? new List<ClientDetail>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetClients, ex);
        }
    }

    public async Task<ClientDetail?> GetClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        ArgumentException.ThrowIfNullOrEmpty(numeroDocumento);

        var parametros = StoredProcedureUtil.FormatParameters(numeroDocumento);
        var parameters = new { parametros, indice = GetClientByDocumentIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<ClientDetail>(StoredProcedureName, parameters);
            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetClient, ex);
        }
    }

    public async Task<OperationResult> CreateClientAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrEmpty(client.numeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.razonSocial);

        var parametros = StoredProcedureUtil.FormatParameters(
            client.idTipoDocumento,
            client.numeroDocumento,
            client.razonSocial,
            client.nombreComercial,
            client.idTipoCliente,
            client.idSector,
            client.idTerritorio,
            client.idCategoria,
            client.idEstadoCliente,
            client.idGrupoEconomico,
            client.usuarioCreacion
        );

        var parameters = new { parametros, indice = CreateClientIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateClient, ex);
        }
    }

    public async Task<OperationResult> UpdateClientAsync(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentException.ThrowIfNullOrEmpty(client.numeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.razonSocial);

        var parametros = StoredProcedureUtil.FormatParameters(
            client.idCliente,
            client.idTipoDocumento,
            client.numeroDocumento,
            client.razonSocial,
            client.nombreComercial,
            client.idTipoCliente,
            client.idSector,
            client.idTerritorio,
            client.idCategoria,
            client.idEstadoCliente,
            client.idGrupoEconomico,
            client.usuarioModificacion
        );

        var parameters = new { parametros, indice = UpdateClientIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateClient, ex);
        }
    }

    public async Task<ClientValidation?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        ArgumentException.ThrowIfNullOrEmpty(numeroDocumento);

        var parametros = StoredProcedureUtil.FormatParameters(numeroDocumento);
        var parameters = new { parametros, indice = ValidateClientIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<ClientValidation>(StoredProcedureName, parameters);
            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ValidateClient, ex);
        }
    }

    public async Task<OperationResult> UpdatePotentialClientAsync(int idEstadoCliente, int usuarioModificacion, string numeroDocumento)
    {
        ArgumentException.ThrowIfNullOrEmpty(numeroDocumento);

        var parametros = StoredProcedureUtil.FormatParameters(numeroDocumento, idEstadoCliente, usuarioModificacion);
        var parameters = new { parametros, indice = UpdatePotentialClientIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdatePotentialClient, ex);
        }
    }
}
