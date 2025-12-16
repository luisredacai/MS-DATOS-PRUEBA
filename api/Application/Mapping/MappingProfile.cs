using AutoMapper;

namespace api.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureClientMappings();
    }

    private static void ConfigureClientMappings()
    {
        // TODO: Agregar el mapping de Clientes aqui
        // Metodo vacio porque se esta utilizando otro metodo para ello
        // DTOs estan creandose en otro lugar 
    }
}
