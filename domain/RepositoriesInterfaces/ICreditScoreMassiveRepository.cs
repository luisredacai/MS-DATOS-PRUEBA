using Domain.Entities;

namespace Domain.RepositoriesInterfaces
{
    public interface ICreditScoreMassiveRepository
    {
        Task<int> GetMassiveLotSizeAsync(int jobTypeId);

        Task<MassiveBatchResult> CreateCreditScoreBatchAsync(List<CreditScoreMassiveItem> items, int jobTypeId);
    }
}
