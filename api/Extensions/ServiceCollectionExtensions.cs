using api.Application.Services;
using domain.RepositoriesInterfaces;
using domain.DomainInterfaces;
using infrastructure.DomainServices;
using infrastructure.Repositories;
using infrastructure.Persistence;

namespace api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IDapperWrapper, DapperWrapper>();
        services.AddScoped<IMongoWrapper, MongoWrapper>();
        // Client services
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IClientRepository, ClientRepository>();
        
        // Contact services
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IContactRepository, ContactRepository>();
        
        // Email services
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IEmailRepository, EmailRepository>();
        
        // Address services
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        
        // Phone services
        services.AddScoped<IPhoneService, PhoneService>();
        services.AddScoped<IPhoneRepository, PhoneRepository>();

        // Factibility services
        services.AddScoped<IFactibilityService, FactibilityService>();
        services.AddScoped<IFactibilityRepository, FactibilityRepository>();

        // Prospect services
        services.AddScoped<IProspectService, ProspectService>();
        services.AddScoped<IProspectRepository, ProspectRepository>();

        services.AddScoped<IProspectMasivoService, ProspectMasivoService>();
        services.AddScoped<IMasivoProspectoRepository, MasivoProspectoRepository>();

        return services;
    }
}