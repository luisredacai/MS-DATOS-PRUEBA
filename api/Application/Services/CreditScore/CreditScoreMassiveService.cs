using api.Application.DTO.CreditScore;
using AutoMapper;
using Domain.Entities;
using Domain.RepositoriesInterfaces;

namespace api.Application.Services.CreditScore
{
    public sealed class CreditScoreMassiveService : ICreditScoreMassiveService
    {
        private readonly ICreditScoreMassiveRepository creditScoreMassiveRepository;
        private readonly IMapper mapper;

        public CreditScoreMassiveService(ICreditScoreMassiveRepository creditScoreMassiveRepository, IMapper mapper)
        {
            this.creditScoreMassiveRepository = creditScoreMassiveRepository;
            this.mapper = mapper;
        }

        public async Task<CreditScoreMassiveConfigResponseDto> GetMassiveConfigAsync(CreditScoreMassiveConfigQueryDto request)
        {
            return new CreditScoreMassiveConfigResponseDto
            {
                JobTypeId = request.JobTypeId,
                Count = await creditScoreMassiveRepository.GetMassiveLotSizeAsync(request.JobTypeId)
            };
        }

        public async Task<MassiveBatchResponseDto> CreateMassiveBatchAsync(CreditScoreMassiveRequestDto request)
        {
            List<CreditScoreMassiveItem> items = mapper.Map<List<CreditScoreMassiveItem>>(request.CreditScoreMassiveItemsDto);

            return mapper.Map<MassiveBatchResponseDto>(await creditScoreMassiveRepository.CreateCreditScoreBatchAsync(items, request.JobTypeId));
        }
    }
}
