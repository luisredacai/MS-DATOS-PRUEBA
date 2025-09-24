using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Exceptions;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using MongoDB.Driver;
using static Infrastructure.Utils.StoredProcedureNames;

namespace Infrastructure.Repositories;

public sealed class FactibilityRepository : IFactibilityRepository
{
    private readonly IDapperWrapper dapperWrapper;
    private readonly IMongoCollection<BatchKind> _collection;
    private readonly IMongoCollection<BatchItem> _collectionItem;
    public FactibilityRepository(IDapperWrapper dapperWrapper, IMongoWrapper mongoWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        if (mongoWrapper == null) throw new ArgumentNullException(nameof(mongoWrapper));
        // Inicializamos la colección de Mongo
        _collection = mongoWrapper.GetCollection<BatchKind>("batch_kinds");
        _collectionItem = mongoWrapper.GetCollection<BatchItem>("batch_items");
    }

    public async Task<(List<FactibilityList> feasibilities, int totalRecords)> GetFeasibilitiesBySimulatorIdAsync(FactibilityFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.InIdSimulator,
            filter.InIdTypeSimulator,
            filter.Page,
            filter.PageSize
        );
        object parameters = new { parametros};

        try
        {
            (IEnumerable<FactibilityList> feasibilities, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<FactibilityList, int>(FactibilityStore.SpFeasibilitiesBySimulatorId, parameters);

            return (feasibilities?.ToList() ?? new List<FactibilityList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetFeasibilites, ex);
        }
    }

    public async Task<OperationResult> CreateFactibilityAsync(FactibilityCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = StoredProcedureUtil.FormatParameters(
            request.InIdSimulator,
            request.InIdTypeSimulator
        );
        var parameters = new {
            parametros,
            indice = Indexes.IndexNull
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpCreateFactibility, parameters);

            (IEnumerable<FactibilityList> feasibilities, IEnumerable<int> countResult) =
              await dapperWrapper.QueryMultipleAsync<FactibilityList, int>(FactibilityStore.SpFeasibilitiesBySimulatorId, parameters);

            var firstItem = feasibilities.FirstOrDefault();
            if (firstItem == null)
            {
                return OperationMessages.DefaultError;
            }

            var kind = new BatchKind
            {
                Kind = firstItem.VcAlias,
                Description = firstItem.VcAlias,
                TakeCount = countResult.FirstOrDefault(), // número total de ítems
                Enabled = true,
                Priority = 1
            };

            // ---- ITEMS (varios detalles asociados al mismo Kind)
            var now = DateTime.UtcNow;
            var detalle = feasibilities.Select(f => new BatchItem
            {
                BatchId = Guid.NewGuid().ToString(),  // puedes usar el mismo batchId si quieres agrupar
                Kind = f.VcAlias,
                Status = "PENDING",
                Attempts = 0,
                NextAttemptAt = now,
                Lease = null,
                IdempotencyKey = null,
                Payload = new Payload
                {
                    N = f.InIdSimulacion,
                    Note = f.VcNombreServicio
                },
                UpdatedAt = now
            }).ToList();

            // ---- Inserciones en Mongo
            await _collection.InsertOneAsync(kind);
            await _collectionItem.InsertManyAsync(detalle);
            return  OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateFactibility, ex);
        }
    }

    public async Task<(List<FactibilityListPending> feasibilities, int totalRecords)> GetFeasibilitiesPending(FactibilityCreate filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.InIdSimulator,
            filter.InIdTypeSimulator
        );
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<FactibilityListPending> feasibilities, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<FactibilityListPending, int>(FactibilityStore.SpFeasibilitiesPending, parameters);

            return (feasibilities?.ToList() ?? new List<FactibilityListPending>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetFeasibilites, ex);
        }
    }
}