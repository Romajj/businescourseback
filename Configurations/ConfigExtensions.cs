using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace businessKyrsBack.Configurations;

public static class ConfigExtensions
{
    public static IServiceCollection AutoRegisterService<TInstance>(
        this IServiceCollection services,
        ServiceLifetime lifetime = ServiceLifetime.Scoped
    )
        where TInstance : class
    {
        var assembly = Assembly.GetExecutingAssembly();
        ServiceDescriptor[] serviceDescriptors = assembly
            .DefinedTypes.Where(type =>
                type is { IsAbstract: false, IsInterface: false }
                && typeof(TInstance).IsAssignableFrom(type)
                && type != typeof(TInstance)
            )
            .Select(type => ServiceDescriptor.Describe(typeof(TInstance), type, lifetime))
            .ToArray();

        foreach (var serviceDescriptor in serviceDescriptors)
        {
            var descriptor = ServiceDescriptor.Describe(
                serviceDescriptor.ImplementationType,
                serviceDescriptor.ImplementationType,
                lifetime
            );
            services.Add(descriptor);
        }

        services.TryAddEnumerable(serviceDescriptors);
        return services;
    }
}
