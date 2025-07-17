using Application.Services;
using Domain.Interfaces;
using Infrastructure.Services;
using Infrastructure.Repositories;
using Infrastructure.Persistence;
using ms.on.domain.ServicesDomain;

namespace Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IServerService, ServerService>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IDapperWrapper, DapperWrapper>();
        
        return services;
    }
} 