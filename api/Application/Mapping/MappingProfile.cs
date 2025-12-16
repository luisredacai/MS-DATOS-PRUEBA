using AutoMapper;
using domain.Entities;

namespace api.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureClientMappings();
    }

    private void ConfigureClientMappings()
    {
        // Mapeo de ClientDetail a ClientDetailListResponseDto
        //CreateMap<ClientDetail, ClientDetailListResponseDto>();

    }
}