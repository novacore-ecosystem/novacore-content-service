using MongoDB.Driver;

using NovaCore.BuildingBlock.BackgroundJobs;
using NovaCore.BuildingBlock.BackgroundJobs.Configuration;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo.Configuration;

namespace NovaCore.Content.Infrastructure.Jobs;

internal static class JobExtensions
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Schedules publishing and purging, unless switched off
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddContentJobs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(ContentJobSettings.Section)
            .Get<ContentJobSettings>() ?? new();
        if (!settings.Enabled) return services;

        services
            .AddOptions<ContentJobSettings>()
            .Bind(configuration.GetSection(ContentJobSettings.Section))
            .Validate(
                HasValidLimits,
                "Jobs needs a positive DeletedRetention and PurgeBatchSize.")
            .ValidateOnStart();

        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");
        var database = new MongoClient(connectionString)
            .GetDatabase(configuration["Mongo:Database"] ?? _defaultDatabase);

        services.AddMongoJobStore(new MongoJobStoreOptions
        {
            Database = database,
        });
        services.AddBackgroundJobs(new BackgroundJobOptions
        {
            WorkerCount = 1,
            MaxAttempts = 3,
        });
        services.AddRecurringJob<PublicationJob>();
        services.AddRecurringJob<PurgeDeletedContentJob>();

        return services;
    }

    /// <summary>
    /// Whether the retention settings are usable
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when usable</returns>
    private static bool HasValidLimits(ContentJobSettings settings)
        => settings.DeletedRetention > TimeSpan.Zero && settings.PurgeBatchSize > 0;
}
