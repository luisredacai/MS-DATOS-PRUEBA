namespace Domain.Entities
{
    public sealed class MassiveBatchResult
    {
        public string BatchId { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public int Size { get; set; }
    }
}
