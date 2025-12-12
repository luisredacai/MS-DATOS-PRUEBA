using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System.Text;
using lib.on.middleware.Extensions;
using lib.on.middleware.Middleware;
using api.Extensions;

namespace api;

public static class Program
{
    public static async Task Main(string[] args)
    {

        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Configuración específica para solucionar el bug de .NET 9
        AppContext.SetSwitch("Microsoft.AspNetCore.Mvc.ApiExplorer.EnableEnhancedModelMetadata", true);
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy => policy
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });
        // Configurar MVC sin ApiExplorer problemático
        builder.Services.AddMvc(options =>
        {
            options.EnableEndpointRouting = true;
            options.SuppressAsyncSuffixInActionNames = false;
        })
        .AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            options.SerializerSettings.Formatting = Formatting.Indented;
        });

        // Configuración específica para solucionar el bug de .NET 9
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
            options.SuppressInferBindingSourcesForParameters = true;
            options.SuppressMapClientErrors = true;
            options.SuppressConsumesConstraintForFormFileParameters = true;
        });

        // Configurar routing para ser case-insensitive
        builder.Services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
            options.LowercaseQueryStrings = true;
            options.AppendTrailingSlash = false;
        });

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Arquitectura Base API",
                Version = "v1",
                Description = "API de la arquitectura base del proyecto"
            });
        });

        builder.Services.AddHttpClient();
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "default-key"))
                };
            });

        builder.Services.AddAutoMapper(typeof(Program).Assembly);
        builder.Services.AddApplicationServices();

        // Configurar WinMiddleware para logging estructurado
        builder.Services.AddWinMiddleware("ms.on.bss.customerservice.d", builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local") || builder.Environment.IsEnvironment("Staging") || builder.Environment.IsEnvironment("Production"));

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local") || builder.Environment.IsEnvironment("Staging") || builder.Environment.IsEnvironment("Production"))
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Arquitectura Base API V1");
                c.RoutePrefix = "swagger";
            });
        }
        app.UseCors("AllowFrontend");
        //app.UseHttpsRedirection();
        app.UseWinMiddleware();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        // Ruta por defecto que redirige a Swagger
        app.MapGet("/", () => Results.Redirect("/swagger"))
           .ExcludeFromDescription();

        await app.RunAsync();
    }
}
