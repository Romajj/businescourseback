using businessKyrsBack.Configurations;

namespace businessKyrsBack.Endpoints;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        services.AutoRegisterService<IEndpoint>(ServiceLifetime.Transient);
        return services;
    }

    public static IApplicationBuilder MapEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api");
        IEnumerable<IEndpoint> endpoints = app.Services.GetRequiredService<
            IEnumerable<IEndpoint>
        >();
        foreach (IEndpoint endpoint in endpoints)
        {
            endpoint.MapEndpoint(group);
        }

        return app;
    }
}
