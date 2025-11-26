using infrastructure.Exceptions;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories;

public sealed class ClientRepository : IClientRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public ClientRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(IEnumerable<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.NumeroDocumento ?? string.Empty,
            filter.RazonSocial ?? string.Empty,
            filter.IdTerritorio?.ToString() ?? string.Empty,
            filter.IdEstadoCliente?.ToString() ?? string.Empty,
            filter.IdTipoCliente?.ToString() ?? string.Empty,
            filter.IdUsuario?.ToString() ?? string.Empty,
            filter.Page,
            filter.Size,
            filter.CorreoUsuario?.ToString() ?? string.Empty
        );

        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<ClientDetail> clients, IEnumerable<TotalRecordsResult> countResult) =
                await dapperWrapper.QueryMultipleAsync<ClientDetail, TotalRecordsResult>(ClientStore.SpFilterClient, parameters);

            return (clients ?? Enumerable.Empty<ClientDetail>(), countResult?.FirstOrDefault()?.TotalRecords ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetClients, ex);
        }
    }

    public async Task<ClientDetail?> GetClientByIdAsync(ClientFilter filter)
    {
        string parametros = StoredProcedureUtil.FormatParameters(
            filter.IdCliente
        );
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            IEnumerable<ClientDetail> result = await dapperWrapper.QueryAsync<ClientDetail>(ClientStore.SpClientSearchById, parameters);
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
        ArgumentException.ThrowIfNullOrEmpty(client.NumeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.RazonSocial);

        string parametros = StoredProcedureUtil.FormatParameters(
            client.IdTipoDocumento,
            client.NumeroDocumento,
            client.RazonSocial,
            client.NombreComercial,
            client.IdTipoCliente,
            client.IdSector,
            client.IdTerritorio,
            client.IdCategoria,
            client.IdEstadoCliente,
            client.IdGrupoEconomico,
            client.UsuarioCreacion
        );

        object parameters = new { parametros, indice = Indexes.Index10 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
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
        ArgumentException.ThrowIfNullOrEmpty(client.NumeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.RazonSocial);

        string parametros = StoredProcedureUtil.FormatParameters(
            client.IdCliente,
            client.IdTipoDocumento,
            client.NumeroDocumento,
            client.RazonSocial,
            client.NombreComercial,
            client.IdTipoCliente,
            client.IdSector,
            client.IdTerritorio,
            client.IdCategoria,
            client.IdEstadoCliente,
            client.IdGrupoEconomico,
            client.UsuarioModificacion
        );

        object parameters = new { parametros, indice = Indexes.Index20 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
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

        string parametros = StoredProcedureUtil.FormatParameters(numeroDocumento);
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            IEnumerable<ClientValidation> result = await dapperWrapper.QueryAsync<ClientValidation>(ClientStore.SpValidateClient, parameters);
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

        string parametros = StoredProcedureUtil.FormatParameters(numeroDocumento, idEstadoCliente, usuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index30 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ClientStore.SpClient, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdatePotentialClient, ex);
        }
    }
}