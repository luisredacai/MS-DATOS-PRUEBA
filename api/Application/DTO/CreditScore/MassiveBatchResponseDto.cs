namespace api.Application.DTO.CreditScore
{
    public sealed class MassiveBatchResponseDto
    {
        public string BatchId { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public int Size { get; set; }
    }
}
