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
            filter.numeroDocumento ?? "",
            filter.razonSocial ?? "",
            filter.idTerritorio?.ToString() ?? "",
            filter.idEstadoCliente?.ToString() ?? "",
            filter.idTipoCliente?.ToString() ?? "",
            filter.idUsuario?.ToString() ?? "",
            filter.page,
            filter.size,
            filter.correoUsuario?.ToString() ?? ""
        );

        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<ClientDetail> clients, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ClientDetail, int>(ClientStore.SpFilterClient, parameters);

            return (clients ?? Enumerable.Empty<ClientDetail>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetClients, ex);
        }
    }

    public async Task<ClientDetail?> GetClientByIdAsync(ClientFilter filter)
    {
        string parametros = StoredProcedureUtil.FormatParameters(
            filter.idCliente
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
        ArgumentException.ThrowIfNullOrEmpty(client.numeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.razonSocial);

        string parametros = StoredProcedureUtil.FormatParameters(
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
        ArgumentException.ThrowIfNullOrEmpty(client.numeroDocumento);
        ArgumentException.ThrowIfNullOrEmpty(client.razonSocial);

        string parametros = StoredProcedureUtil.FormatParameters(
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