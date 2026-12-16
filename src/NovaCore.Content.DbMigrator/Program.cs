using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Content.Application.Common.ContentTypes;
using NovaCore.Content.DbMigrator.Hosting;
using NovaCore.Content.Infrastructure.Tenancy;
using NovaCore.Content.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) =>
                {
                    await scope
                        .GetRequiredService<ContentDbContext>()
                        .Database
                        .MigrateAsync(token);

                    var contentTypeProvisioner = scope.GetRequiredService<ISystemContentTypeProvisioner>();
                    await contentTypeProvisioner.EnsureDefaultsAsync(token);
                },
                ct);
        }
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Content.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Content.DbMigrator failed");
    return 1;
}

logger.LogInformation("Content.DbMigrator completed");
return 0;
