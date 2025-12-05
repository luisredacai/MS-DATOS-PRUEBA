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

    public async Task<(IEnumerable<ProspectList> feasibilities, int totalRecords)> GetMassProspectLoadHeaderAsync(ProspectFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.InIdSimulator,
            filter.InIdTypeSimulator,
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
}

