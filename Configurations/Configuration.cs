using businessKyrsBack.Database;
using businessKyrsBack.Endpoints;
using businessKyrsBack.FileFolder;
using businessKyrsBack.Hangfire;
using businessKyrsBack.Translation.Services;
using businessKyrsBack.UserFolder.Authorization;
using businessKyrsBack.UserFolder.CourseFolder.Services;
using businessKyrsBack.UserFolder.Services.Certificates;

namespace businessKyrsBack.Configurations;

public static class Configuration
{
    public static IServiceCollection AddConfiguration(
        this IServiceCollection services,
        WebApplicationBuilder builder
    )
    {
        var configuration = builder.Configuration;

        services.AddDataBaseConfig(configuration);
        services.AddCorsConfig(configuration);
        services.AddMediatR(x => x.RegisterServicesFromAssemblyContaining<Program>());
        services.AddEndpoints();
        services.AddFileConfig();
        services.AddAuthConfig(configuration);
        services.AddEmailSenderConfig(configuration);
        services.AddSwaggerConfig();
        services.AddHangfireConfig(configuration);
        services.AddHttpContextAccessor();
        services.AddTransient<TranslationService>();
        services.AddScoped<ModuleCompletionService>();
        services.AddScoped<CertificateFileService>();
        services.AddScoped<UserCertificateService>();
        
        return services;
    }
}
