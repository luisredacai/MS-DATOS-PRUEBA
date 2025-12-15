using api.Application.Mapping;
using api.Application.Services;
using domain.DomainInterfaces;
using domain.RepositoriesInterfaces;
using infrastructure.DomainServices;
using infrastructure.Persistence;
using infrastructure.Repositories;

namespace api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDapperWrapper, DapperWrapper>();
        services.AddScoped<IMongoWrapper, MongoWrapper>();

        services.AddAutoMapper(typeof(MappingProfile));
        services.AddAutoMapper(typeof(CreditScoreMappingProfile));

        services.AddScoped<IClientCrmService, ClientCrmService>();
        services.AddScoped<IClientCrmRepository, ClientCrmRepository>();

        return services;
    }
}