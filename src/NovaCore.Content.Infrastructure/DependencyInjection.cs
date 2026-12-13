using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.Content.Infrastructure.Jobs;
using NovaCore.Content.Infrastructure.Messaging;

namespace NovaCore.Content.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers events and scheduled work.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddAppLogger()
            .AddMessaging(configuration)
            .AddContentJobs(configuration);

        return services;
    }
}
