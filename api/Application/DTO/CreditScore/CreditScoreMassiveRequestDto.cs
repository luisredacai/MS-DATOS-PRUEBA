namespace api.Application.DTO.CreditScore
{
    public sealed class CreditScoreMassiveRequestDto
    {
        public List<CreditScoreMassiveItemDto> CreditScoreMassiveItemsDto { get; set; } = [];
        public int JobTypeId { get; set; }
    }
}
