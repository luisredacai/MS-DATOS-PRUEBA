using AutoMapper;
using api.Application.DTO.Client;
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
        CreateMap<ClientDetail, ClientDetailListResponseDto>();

        // Mapeo de Client a ClientItemListResponseDto
        CreateMap<Client, ClientItemListResponseDto>();
        
        // Mapeo de DTOs a entidades
        CreateMap<ClientRequestDto, Client>();
        CreateMap<ClientUpdateRequestDto, Client>();
        
        // Mapeo de CustomerProspect a CustomerProspectResponseDto
        CreateMap<CustomerProspect, CustomerProspectResponseDto>();
    }
}