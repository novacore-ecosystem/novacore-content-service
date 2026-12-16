using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.Content.Persistence.Engine;
using NovaCore.Content.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Content.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access; the multi-tenancy services must be registered first
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<ContentDbContext>(options);

        return services;
    }

    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(ContentDbContext));

        return services;
    }

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(ContentDbContext));

        return services;
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, ContentUnitOfWork>();

        return services;
    }

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            builder.Entity<ContentType>().IsRoot(x => x.Id);
            builder
                .Entity<ContentFieldDefinition>()
                .BelongsTo<ContentType>(x => x.ContentTypeId);
            builder.Entity<Taxonomy>().IsRoot(x => x.Id);
            builder.Entity<ContentItem>().IsRoot(x => x.Id);
            builder
                .Entity<ContentVersion>()
                .BelongsTo<ContentItem>(x => x.ContentItemId);
            builder
                .Entity<ContentLocalization>()
                .BelongsTo<ContentVersion>(x => x.VersionId);
            builder
                .Entity<ContentPublication>()
                .BelongsTo<ContentItem>(x => x.ContentItemId);
            builder
                .Entity<ContentContributor>()
                .BelongsTo<ContentItem>(x => x.ContentItemId);
            builder
                .Entity<ContentRelationship>()
                .BelongsTo<ContentItem>(x => x.ContentItemId);
            builder
                .Entity<ProductReview>()
                .BelongsTo<ContentItem>(x => x.ContentItemId);
        });

        return services;
    }
}
