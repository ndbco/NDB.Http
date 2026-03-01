using Microsoft.Extensions.DependencyInjection;
using NDB.Http.Abstractions;
using NDB.Http.Services;

namespace NDB.Http.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNdbHttp(this IServiceCollection services)
    {
        services.AddScoped<IHttpClientHelper, HttpClientHelper>();
        services.AddHttpClient();

        var serviceTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => a.GetTypes())
                        .Where(t => !t.IsAbstract && !t.IsInterface)
                        .Where(t => typeof(IServiceApi).IsAssignableFrom(t));

        foreach (var implementation in serviceTypes)
        {
            var interfaces = implementation.GetInterfaces()
                .Where(i => i != typeof(IServiceApi));

            foreach (var iface in interfaces)
            {
                services.AddScoped(iface, implementation);
            }
        }

        return services;
    }
}
