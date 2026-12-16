using MediatR;

using NovaCore.BuildingBlock.BackgroundJobs.Jobs;
using NovaCore.Content.Application.Features.Contents.Commands.PurgeDeletedContent;
using NovaCore.Content.Infrastructure.Tenancy;

namespace NovaCore.Content.Infrastructure.Jobs;

/// <summary>
/// Removes deleted content for good once its retention has passed
/// </summary>
public sealed class PurgeDeletedContentJob(
    ITenantRunner tenantRunner,
    TimeProvider timeProvider,
    IOptions<ContentJobSettings> settings,
    IAppLogger<PurgeDeletedContentJob> logger) : IRecurringJob
{
    public string JobId => "content-purge";
    public string CronExpression => "0 * * * *";
    public bool IsInit => false;

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var deletedBefore = timeProvider.GetUtcNow().UtcDateTime - settings.Value.DeletedRetention;
        var command = new PurgeDeletedContentCommand(
            deletedBefore,
            settings.Value.PurgeBatchSize);
        var tenantIds = await tenantRunner.ListAsync(cancellationToken);

        foreach (var tenantId in tenantIds)
        {
            try
            {
                await tenantRunner.RunAsync(
                    tenantId,
                    (services, token) => services
                        .GetRequiredService<ISender>()
                        .Send(command, token),
                    cancellationToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.Error(
                    error,
                    "Purge of tenant {TenantId} failed",
                    tenantId);
            }
        }
    }
}
