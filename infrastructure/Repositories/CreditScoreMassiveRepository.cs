using domain.Common;
using domain.Entities;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using infrastructure.Persistence;
using MongoDB.Driver;

namespace Infrastructure.Repositories
{
    public sealed class CreditScoreMassiveRepository : ICreditScoreMassiveRepository
    {
        private readonly IMongoCollection<BatchConfig> batchConfigCollection;
        private readonly IMongoCollection<BatchProcess> batchProcessCollection;
        private readonly IMongoCollection<BatchDetailGeneric> batchDetailCollection;
        private readonly IMongoCollection<Counter> counters;

        public CreditScoreMassiveRepository(IMongoWrapper mongoWrapper)
        {
            batchConfigCollection = mongoWrapper.GetCollection<BatchConfig>(BatchStatus.BatchConfigCollectionName);
            batchProcessCollection = mongoWrapper.GetCollection<BatchProcess>(BatchStatus.BatchProcessCollectionName);
            batchDetailCollection = mongoWrapper.GetCollection<BatchDetailGeneric>(BatchStatus.BatchDetailCollectionName);
            counters = mongoWrapper.GetCollection<Counter>(BatchStatus.CounterCollectionName);
        }

        public async Task<int> GetMassiveLotSizeAsync(int jobTypeId)
        {
            return (await batchConfigCollection.Find(x => x.JobTypeId == jobTypeId).FirstOrDefaultAsync())!.Count;
        }

        public async Task<MassiveBatchResult> CreateCreditScoreBatchAsync(List<CreditScoreMassiveItem> items, int jobTypeId)
        {
            string batchId = BatchStatus.BatchPrefix + DateTime.UtcNow.ToString(BatchStatus.BatchIdDateFormat);
            List<int> itemIds = await GetNextItemIdBatchAsync(jobTypeId, items.Count);
            DateTime now = DateTime.UtcNow;
            string transactionId = Guid.NewGuid().ToString();

            BatchProcess process = BuildBatchProcess(batchId, transactionId, jobTypeId, items.Count, now);
            List<BatchDetailGeneric> details = BuildBatchDetails(items, itemIds, batchId, jobTypeId, now);


            await batchProcessCollection.InsertOneAsync(process);
            await batchDetailCollection.InsertManyAsync(details);

            return new MassiveBatchResult { BatchId = batchId, TransactionId = transactionId, Size = items.Count };
        }
        private static BatchProcess BuildBatchProcess(string batchId, string transactionId, int jobTypeId, int size, DateTime now)
        {
            return new BatchProcess
            {
                batch_id = batchId,
                transaction_id = transactionId,
                job_type_id = jobTypeId,
                size = size,
                status = BatchStatus.ProcessPending,
                attempts = 0,
                created_at = now,
                updated_at = now,
                ready_at = now
            };
        }

        private static List<BatchDetailGeneric> BuildBatchDetails(List<CreditScoreMassiveItem> items, List<int> itemIds, string batchId, int jobTypeId, DateTime now)
        {
            return items.Select((item, index) => new BatchDetailGeneric
            {
                job_type_id = jobTypeId,
                item_id = itemIds[index],
                batch_id = batchId,
                status = BatchStatus.DetailPending,
                attempts = 0,
                next_attempt_at = now,
                lease = null,
                payload = new
                {
                    CodTipoPersona = item.CodTipoPersona,
                    CodTipoDoc = item.CodTipoDoc,
                    Origen = item.Origen,
                    NumeroDocumento = item.NumeroDocumento,
                    TiempoVigencia = item.TiempoVigencia,
                    CorreoUsuario = item.CorreoUsuario
                },
                created_at = now,
                updated_at = now
            }).ToList();
        }
        private async Task<List<int>> GetNextItemIdBatchAsync(int jobTypeId, int requestedSize)
        {
            int batchSize = ((requestedSize + 9) / 10) * 10;
            Counter counter = await counters.FindOneAndUpdateAsync(Builders<Counter>.Filter.Eq(c => c._id, $"{BatchStatus.CounterKeyPrefix}{jobTypeId}"), Builders<Counter>.Update.Inc(c => c.seq, batchSize), new FindOneAndUpdateOptions<Counter> { IsUpsert = true, ReturnDocument = ReturnDocument.After });

            return Enumerable.Range(counter.seq - batchSize + 1, batchSize).ToList();
        }

    }
}
