using api.Application.Mapping;
using api.Application.Services;
using api.Application.Services.CreditScore;
using domain.DomainInterfaces;
using domain.RepositoriesInterfaces;
using Domain.RepositoriesInterfaces;
using infrastructure.DomainServices;
using infrastructure.Persistence;
using infrastructure.Repositories;
using Infrastructure.Repositories;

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

        services.AddScoped<ICreditScoreMassiveService, CreditScoreMassiveService>();
        services.AddScoped<ICreditScoreMassiveRepository, CreditScoreMassiveRepository>();


        services.AddAutoMapper(typeof(MappingProfile));
        services.AddAutoMapper(typeof(CreditScoreMappingProfile));


        // Prospect services
        services.AddScoped<IProspectService, ProspectService>();
        services.AddScoped<IProspectRepository, ProspectRepository>();

<<<<<<< HEAD
        services.AddScoped<IClientCrmService, ClientCrmService>();
        services.AddScoped<IClientCrmRepository, ClientCrmRepository>();

=======
>>>>>>> feature/implementacion_prospecto
        services.AddScoped<IProspectMasivoService, ProspectMasivoService>();
        services.AddScoped<IMasivoProspectoRepository, MasivoProspectoRepository>();

        return services;
    }
}