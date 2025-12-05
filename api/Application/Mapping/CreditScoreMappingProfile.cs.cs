using api.Application.DTO.CreditScore;
using AutoMapper;
using Domain.Entities;

namespace api.Application.Mapping
{
    public sealed class CreditScoreMappingProfile : Profile
    {
        public CreditScoreMappingProfile()
        {
            CreateMap<CreditScoreMassiveItemDto, CreditScoreMassiveItem>();
            CreateMap<MassiveBatchResult, MassiveBatchResponseDto>();
        }
    }
}
