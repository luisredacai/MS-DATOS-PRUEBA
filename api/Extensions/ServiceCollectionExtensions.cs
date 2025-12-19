using api.Application.Mapping;
using api.Application.Services;
using domain.DomainInterfaces;
using domain.RepositoriesInterfaces;
using infrastructure.DomainServices;
using infrastructure.Persistence;
using infrastructure.Persistence.Factory;
using infrastructure.Repositories;

namespace api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPostgresConnectionFactory, PostgresConnectionFactory>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDapperWrapper, DapperWrapper>();
        services.AddScoped<IMongoWrapper, MongoWrapper>();
        services.AddScoped<IPostgresWrapper, PostgresWrapper>();
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddScoped<IClientIntranetService, ClientIntranetService>();
        services.AddScoped<IClientIntranetRepository, ClientIntranetRepository>();

        return services;
    }
}
