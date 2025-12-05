using api.Application.DTO.CreditScore;

namespace api.Application.Services.CreditScore
{
    public interface ICreditScoreMassiveService
    {
        Task<CreditScoreMassiveConfigResponseDto> GetMassiveConfigAsync(CreditScoreMassiveConfigQueryDto request);
        Task<MassiveBatchResponseDto> CreateMassiveBatchAsync(CreditScoreMassiveRequestDto request);
    }
}
