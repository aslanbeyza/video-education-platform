using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Platform.Discovery.Application;
using Platform.Discovery.Contracts;

namespace Platform.Discovery.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDiscovery(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DiscoveryDbContext>((provider, options) =>
        {
            options.UseNpgsql(configuration.GetConnectionString("Discovery"));
            var counter = provider.GetService<QueryCountingInterceptor>();
            if (counter is not null)
            {
                options.AddInterceptors(counter);
            }
        });

        services.AddScoped<ICourseListReader, ListCoursesReader>();
        services.AddScoped<IListCourses, ListCoursesHandler>();
        services.AddHostedService<DiscoverySchemaInitializer>();
        return services;
    }
}
