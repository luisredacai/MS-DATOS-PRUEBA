using System.Diagnostics.Metrics;
using System.Text.Json;
using System.Transactions;
using domain.Entities.Factibility;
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
    private readonly IMongoCollection<BatchProcess> _collection;
    private readonly IMongoCollection<BatchConfig> _collectionConfig;
    private readonly IMongoCollection<BatchDetail> _collectionItem;
    private readonly IMongoCollection<Counter> counters;
    public FactibilityRepository(IDapperWrapper dapperWrapper, IMongoWrapper mongoWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        if (mongoWrapper == null) throw new ArgumentNullException(nameof(mongoWrapper));
        // Inicializamos la colección de Mongo
        _collection = mongoWrapper.GetCollection<BatchProcess>("batch_process");
        _collectionConfig = mongoWrapper.GetCollection<BatchConfig>("batch_config");
        _collectionItem = mongoWrapper.GetCollection<BatchDetail>("batch_detail");
        counters = mongoWrapper.GetCollection<Counter>("counters");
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
            request.InIdSimulator
        );
        var parameters = new {
            parametros
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpCreateFactibility, parameters);

            (IEnumerable<FactibilityListPending> feasibilities, IEnumerable<int> countResult) =
              await dapperWrapper.QueryMultipleAsync<FactibilityListPending, int>(FactibilityStore.SpFeasibilitiesPending, parameters);

            if (!feasibilities.Any())
                return OperationMessages.DefaultError;

            var batchConfig = await _collectionConfig
           .Find(x => x.JobTypeId == 1) // o el que corresponda según request
           .FirstOrDefaultAsync();

            int lotSize = batchConfig?.Count ?? 10;

            var groups = feasibilities
            .Select((f, index) => new { f, index })
            .GroupBy(x => x.index / lotSize)
            .Select(g => g.Select(x => x.f).ToList())
            .ToList();
            foreach (var group in groups)
            {
                string batchId = "BATCH-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
                var itemIds = await FactibilityRepository
                .GetNextItemIdBatchAsync(counters, 1, group.Count);
                var process = new BatchProcess
                {
                    batch_id = batchId,
                    transaction_id = Guid.NewGuid().ToString(), 
                    job_type_id = 1,
                    size = group.Count,
                    status = "pending",
                    attempts = 0,
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow,
                    ready_at = DateTime.UtcNow
                };

                // ---- ITEMS (varios detalles asociados al mismo Kind)
                var detalle = group.Select((f, index) => new BatchDetail
                {
                    job_type_id = 1,
                    item_id = itemIds[index],
                    batch_id = batchId,
                    status = "pending",
                    attempts = 0,
                    next_attempt_at = DateTime.UtcNow,
                    lease = null,
                    payload = new Payload
                    {
                        InIdSimulator = f.InIdSimulacion,
                        InIdResultadoAsignacion = f.InIdResultadoAsignacionCliente,
                        InIdTipoTecnologia = f.InIdTipoTecnologia,
                        InIdServicio = f.InIdServicio,
                        VcNombreServicio = f.VcNombreServicio,
                        VcAlias = f.VcAlias,
                        DeLatitud = f.DeLatitud,
                        DeLongitud = f.DeLongitud,
                        VcUsuarioCreacion = f.VcUsuarioCreacion,
                        BiEsProvincia = f.BiEsProvincia,
                        VcMedioFisico = f.VcMedioFisico,
                        VcNombreProvincia = f.VcNombreProvincia,
                        InTieneHilo = f.InTieneHilo,
                        InTipoInstalacion = f.InTipoInstalacion,
                        VcTicketReenvio = f.VcTicketReenvio,
                        VcRazonSocial = f.VcRazonSocial,
                        VcNumeroDocumento = f.VcNumeroDocumento
                    },
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow
                }).ToList();

                // ---- Inserciones en Mongo
                await _collection.InsertOneAsync(process);
                await _collectionItem.InsertManyAsync(detalle);
            }

            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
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
            filter.InIdSimulator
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

    public static async Task<List<int>> GetNextItemIdBatchAsync(
            IMongoCollection<Counter> counters, int jobTypeId, int requestedSize)
    {
        string key = $"item_id:{jobTypeId}";

        // 🔹 Siempre redondeamos a múltiplos de 10 (ej. si pides 3, reservamos 10; si pides 12, reservamos 20)
        int batchSize = ((requestedSize + 9) / 10) * 10;

        var filter = Builders<Counter>.Filter.Eq(c => c._id, key);
        var update = Builders<Counter>.Update.Inc(c => c.seq, batchSize);

        var options = new FindOneAndUpdateOptions<Counter>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        // 🔹 Operación atómica en Mongo
        var counter = await counters.FindOneAndUpdateAsync(filter, update, options);

        int lastSeq = counter.seq;
        int firstSeq = lastSeq - batchSize + 1;

        // 🔹 Devolvemos toda la secuencia reservada
        return Enumerable.Range(firstSeq, batchSize).ToList();
    }
    public async Task<OperationResult> UpdateTicketFactibilityAsync(FactibilityUpdateTicket request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = StoredProcedureUtil.FormatParameters(
            request.InIdSimulator,
            request.InIdResultadoAsignacion,
            request.VcNumeroTicket
        );
        var parameters = new
        {
            parametros
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpUpdateTicketFactibility, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }
    public async Task<OperationResult> UpdateFactibilityResponseGponAsync(FactibilityUpdateGpon request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = StoredProcedureUtil.FormatParameters(
            request.InIdSimulator,
            request.InIdResultadoAsignacion,
            request.VcEstadoFactibilidad,
            request.VcObservacion
        );
        var parameters = new
        {
            parametros
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpUpdateFactibilityResponseGpon, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }
    public async Task<OperationResult> UpdateFactibilityResponseOpticoreAsync(FactibilityUpdateOpticore request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = StoredProcedureUtil.FormatParameters(
            request.VcNumeroTicket,
            request.VcEstadoFactibilidad,
            request.InNumeroDia,
            request.DeCosto,
            request.DeTipoCambio,
            request.VcObservacion,
            request.VcUsuarioRespuesta
        );
        var parameters = new
        {
            parametros
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpUpdateFactibilityResponseOpticore, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }
    public async Task<OperationResult> CreateForwardingFactibilityAsync(FactibilityForwardingRequestDto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string parametros = JsonSerializer.Serialize(request.Data);
        var parameters = new
        {
            parametros
        };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(FactibilityStore.SpCreateForwardingFactibility, parameters);

            (IEnumerable<FactibilityListPending> feasibilities, IEnumerable<int> countResult) =
              await dapperWrapper.QueryMultipleAsync<FactibilityListPending, int>(FactibilityStore.SpFeasibilitiesForwardingPending, parameters);

            if (!feasibilities.Any())
                return OperationMessages.DefaultError;

            var batchConfig = await _collectionConfig
           .Find(x => x.JobTypeId == 1) // o el que corresponda según request
           .FirstOrDefaultAsync();

            int lotSize = batchConfig?.Count ?? 10;

            var groups = feasibilities
            .Select((f, index) => new { f, index })
            .GroupBy(x => x.index / lotSize)
            .Select(g => g.Select(x => x.f).ToList())
            .ToList();
            foreach (var group in groups)
            {
                string batchId = "BATCH-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
                var itemIds = await FactibilityRepository
                .GetNextItemIdBatchAsync(counters, 1, group.Count);
                var process = new BatchProcess
                {
                    batch_id = batchId,
                    transaction_id = Guid.NewGuid().ToString(),
                    job_type_id = 1,
                    size = group.Count,
                    status = "pending",
                    attempts = 0,
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow,
                    ready_at = DateTime.UtcNow
                };

                // ---- ITEMS (varios detalles asociados al mismo Kind)
                var detalle = group.Select((f, index) => new BatchDetail
                {
                    job_type_id = 1,
                    item_id = itemIds[index],
                    batch_id = batchId,
                    status = "pending",
                    attempts = 0,
                    next_attempt_at = DateTime.UtcNow,
                    lease = null,
                    payload = new Payload
                    {
                        InIdSimulator = f.InIdSimulacion,
                        InIdResultadoAsignacion = f.InIdResultadoAsignacionCliente,
                        InIdTipoTecnologia = f.InIdTipoTecnologia,
                        InIdServicio = f.InIdServicio,
                        VcNombreServicio = f.VcNombreServicio,
                        VcAlias = f.VcAlias,
                        DeLatitud = f.DeLatitud,
                        DeLongitud = f.DeLongitud,
                        VcUsuarioCreacion = f.VcUsuarioCreacion,
                        BiEsProvincia = f.BiEsProvincia,
                        VcMedioFisico = f.VcMedioFisico,
                        VcNombreProvincia = f.VcNombreProvincia,
                        InTieneHilo = f.InTieneHilo,
                        InTipoInstalacion = f.InTipoInstalacion,
                        VcTicketReenvio = f.VcTicketReenvio,
                        VcRazonSocial = f.VcRazonSocial,
                        VcNumeroDocumento  = f.VcNumeroDocumento
                    },
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow
                }).ToList();

                // ---- Inserciones en Mongo
                await _collection.InsertOneAsync(process);
                await _collectionItem.InsertManyAsync(detalle);
            }

            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateFactibility, ex);
        }
    }
}