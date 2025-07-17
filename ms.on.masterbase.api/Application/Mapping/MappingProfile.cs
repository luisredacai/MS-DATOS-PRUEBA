using AutoMapper;
using Application.DTO.Server;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureServerMappings();
    }

    private void ConfigureServerMappings()
    {
        CreateMap<Server, ServerItemListResponseDto>();
        
            CreateMap<ServerRequestDto, Server>()
            .ForMember(destino => destino.Id, option => option.Ignore())
            .ForMember(destino => destino.CreatedAt, option => option.Ignore())
            .ForMember(destino => destino.UpdatedAt, option => option.Ignore())
            .ForMember(destino => destino.CreatedBy, option => option.Ignore())
            .ForMember(destino => destino.UpdatedBy, option => option.Ignore());

        CreateMap<ServerFilterRequestDto, ServerFilter>();
    }
} 