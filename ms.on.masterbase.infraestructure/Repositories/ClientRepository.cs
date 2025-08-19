using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using Infrastructure.Exceptions;
using static Infrastructure.Utils.StoredProcedureNames;

namespace Infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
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

        var parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<ClientDetail> clients, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ClientDetail, int>(ClientStore.SpFilterClient, parameters);

            return (clients?.ToList() ?? new List<ClientDetail>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetClients, ex);
        }
    }

    public async Task<ClientDetail?> GetClientByIdAsync(int idCliente)
    {
        if (idCliente <= 0)
        {
            throw new ArgumentException("El ID del cliente debe ser mayor que 0", nameof(idCliente));
        }

        var parametros = StoredProcedureUtil.FormatParameters(idCliente);
        var parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            var result = await dapperWrapper.QueryAsync<ClientDetail>(ClientStore.SpClientSearchById, parameters);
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

        var parameters = new { parametros, indice = Indexes.Index10 };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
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

        var parameters = new { parametros, indice = Indexes.Index20 };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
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
        var parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            var result = await dapperWrapper.QueryAsync<ClientValidation>(ClientStore.SpValidateClient, parameters);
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
        var parameters = new { parametros, indice = Indexes.Index30 };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdatePotentialClient, ex);
        }
    }
}