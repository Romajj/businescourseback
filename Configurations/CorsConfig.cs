namespace businessKyrsBack.Configurations;

public class CorsOptions
{
    public const string Key = "CorsOptions";
    public string[] AllowedOrigins =>
        AllowedCorsOrigins.Split(",", StringSplitOptions.RemoveEmptyEntries);
    public string AllowedCorsOrigins { get; set; } = "";
}

public static class CorsConfig
{
    public static string CorsKey = "CorsPolicy";

    public static IServiceCollection AddCorsConfig(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddCors(x =>
            x.AddPolicy(
                CorsKey,
                policy =>
                {
                    var corsOptions = new CorsOptions();
                    configuration.GetSection(CorsOptions.Key).Bind(corsOptions);

                    policy
                        .WithOrigins(corsOptions.AllowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
            )
        );

        return services;
    }
}
