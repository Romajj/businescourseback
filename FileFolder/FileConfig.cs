using businessKyrsBack.Configurations;
using businessKyrsBack.FileFolder.Services;
using businessKyrsBack.FileFolder.Services.GetFileService;

namespace businessKyrsBack.FileFolder;

public static class FileConfig
{
    public static IServiceCollection AddFileConfig(this IServiceCollection services)
    {
        services.AutoRegisterService<FileService>();
        services.AutoRegisterService<IGetFileService>();
        services.AddScoped<GetFileServiceCollection>();
        services.AddAntiforgery(options => options.HeaderName = "X-XSRF-TOKEN");

        return services;
    }
}
