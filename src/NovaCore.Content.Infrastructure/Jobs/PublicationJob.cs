using MediatR;

using NovaCore.BuildingBlock.BackgroundJobs.Jobs;
using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Features.Contents.Commands.ApplyDueContent;
using NovaCore.Content.Infrastructure.Tenancy;

namespace NovaCore.Content.Infrastructure.Jobs;

/// <summary>
/// Applies planned releases and expiries of the host and of every tenant once a minute
/// </summary>
public sealed class PublicationJob(
    ITenantRunner tenantRunner,
    TimeProvider timeProvider,
    IAppLogger<PublicationJob> logger) : IRecurringJob
{
    public string JobId => "content-publications";
    public string CronExpression => "* * * * *";
    public bool IsInit => false;

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var tenantIds = await tenantRunner.ListAsync(cancellationToken);

        foreach (var tenantId in tenantIds)
        {
            try
            {
                await RunTenantAsync(tenantId, cancellationToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.Error(
                    error,
                    "Publications of tenant {TenantId} failed",
                    tenantId);
            }
        }
    }

    /// <summary>
    /// Applies what is due for one tenant, each item in its own scope
    /// </summary>
    /// <param name="tenantId">Tenant</param>
    private async Task RunTenantAsync(
        Guid? tenantId,
        CancellationToken ct)
    {
        IReadOnlyList<Guid> dueIds = [];
        await tenantRunner.RunAsync(
            tenantId,
            async (services, token) =>
            {
                var reads = services.GetRequiredService<IContentReadService>();
                dueIds = await reads.ListDueIdsAsync(
                    timeProvider.GetUtcNow().UtcDateTime,
                    token);
            },
            ct);

        foreach (var contentId in dueIds)
        {
            var command = new ApplyDueContentCommand(contentId);
            await tenantRunner.RunAsync(
                tenantId,
                (services, token) => services
                    .GetRequiredService<ISender>()
                    .Send(command, token),
                ct);
        }
    }
}
