using System.Diagnostics.Metrics;
using System.Text.Json;
using System.Transactions;
using infrastructure.Exceptions;
using MongoDB.Driver;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories;
public sealed class ProspectRepository:IProspectRepository
{
    private readonly IDapperWrapper dapperWrapper;
    public ProspectRepository(IDapperWrapper dapperWrapper, IMongoWrapper mongoWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        if (mongoWrapper == null) throw new ArgumentNullException(nameof(mongoWrapper));
    }

    public async Task<(IEnumerable<ProspectList> feasibilities, int totalRecords)> GetMassProspectLoadHeaderAsync(ProspectFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.FechaInicio,
            filter.FechaFinal,
            filter.IdEstado,
            filter.Solicitud,
            filter.Page,    
            filter.PageSize
        );
        object parameters = new { parametros };

        try
        {
            (IEnumerable<ProspectList> feasibilities, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ProspectList, int>(ProspectStore.SpFiltrarCabeceraCargaMasivoProspectos, parameters);

            return (feasibilities ?? Enumerable.Empty<ProspectList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetFeasibilites, ex);
        }
    }

    public async Task<(IEnumerable<ProspectDetailList> feasibilities, int totalRecords)> GetMassProspectLoadDetailAsync(ProspectDetailFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.IdCargaMasivaProspecto,
            filter.Page,
            filter.PageSize
        );
        object parameters = new { parametros };

        try
        {
            (IEnumerable<ProspectDetailList> feasibilities, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ProspectDetailList, int>(ProspectStore.SpDetalleMasivoProspectos, parameters);

            return (feasibilities ?? Enumerable.Empty<ProspectDetailList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetFeasibilites, ex);
        }
    }

    public async Task<OperationResult> UpdateMassProspectLoadHeaderStateAsync(ProspectUpdateState request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = StoredProcedureUtil.FormatParameters(
            request.IdMasivoProspecto,
            request.IdEstado,
            request.UsuarioModificacion
        );
        object parameters = new
        {
            parametros
        };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectStore.SpCambiarEstadoCabeceraCargaMasivoProspectos, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

    public async Task<OperationResult> CreateMassProspectLoadHeaderAsync(ProspectHeaderCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.NombreCabecera?.ToString() ?? string.Empty,
            request.IdEstado?.ToString() ?? string.Empty,
            request.IdUsuarioCreacion?.ToString() ?? string.Empty
        );

        object parameters = new { parametros, indice = Indexes.Index10 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectStore.SpRegistroCabeceraCargaMasivoProspectos, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
}

