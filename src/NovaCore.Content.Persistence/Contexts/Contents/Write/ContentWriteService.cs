using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;
using NovaCore.Content.Persistence.Contexts.Contents.Repositories;
using NovaCore.Content.Persistence.Engine;

namespace NovaCore.Content.Persistence.Contexts.Contents.Write;

public sealed class ContentWriteService(
    IContentItemRepository repository,
    ContentDbContext context,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IContentWriteService, IPersistenceService
{
    public async Task AddAsync(
        ContentItem item,
        CancellationToken ct = default)
    {
        await repository.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateDetailsAsync(
        Guid id,
        ContentDetails details,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            item => item.UpdateDetails(
                details.Slug,
                details.Visibility,
                details.AuthorId,
                details.ThumbnailUrl),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetTaxonomiesAsync(
        Guid id,
        IReadOnlyCollection<Guid> taxonomyIds,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.SetTaxonomies(taxonomyIds),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetContributorsAsync(
        Guid id,
        IReadOnlyCollection<(Guid UserId, ContributorRole Role)> contributors,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.SetContributors(contributors),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<Guid> AddRelationshipAsync(
        Guid id,
        RelationshipType type,
        Guid targetId,
        CancellationToken ct = default)
    {
        var relationshipId = Guid.Empty;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => relationshipId = item.AddRelationship(type, targetId).Id,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return relationshipId;
    }

    public async Task RemoveRelationshipAsync(
        Guid id,
        Guid relationshipId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.RemoveRelationship(relationshipId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetReviewAsync(
        Guid id,
        ReviewVerdict verdict,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.SetReview(
                verdict.ProductId,
                verdict.Rating,
                verdict.Pros,
                verdict.Cons),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<Guid> CreateVersionAsync(
        Guid id,
        Guid? sourceVersionId,
        Guid createdBy,
        CancellationToken ct = default)
    {
        var versionId = Guid.Empty;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => versionId = sourceVersionId is null
                ? item.CreateVersion(createdBy).Id
                : item.CopyVersion(sourceVersionId.Value, createdBy).Id,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return versionId;
    }

    public async Task SaveLocalizationAsync(
        Guid id,
        Guid versionId,
        LocalizedContent content,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.SaveLocalization(versionId, content),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SubmitVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.SubmitVersion(versionId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ApproveVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.ApproveVersion(versionId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RejectVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.RejectVersion(versionId),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ContentItem> PublishAsync(
        Guid id,
        Guid versionId,
        DateTime? expiresAt,
        CancellationToken ct = default)
    {
        ContentItem published = null!;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item =>
            {
                item.Publish(
                    versionId,
                    now,
                    expiresAt);
                published = item;
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return published;
    }

    public async Task ScheduleAsync(
        Guid id,
        Guid versionId,
        DateTime scheduledAt,
        DateTime? expiresAt,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.Schedule(
                versionId,
                scheduledAt,
                expiresAt,
                now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task CancelScheduleAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.CancelSchedule(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ContentItem?> ApplyDueAsync(
        Guid id,
        CancellationToken ct = default)
    {
        ContentItem? released = null;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item =>
            {
                if (item.PublishDue(now))
                    released = item;

                item.ExpireDue(now);
            },
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        return released;
    }

    public async Task UnpublishAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.Unpublish(now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        await repository.UpdateAsync(
            id,
            IncludeAll,
            item => item.Archive(now),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            item => item.MarkDeleted(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RestoreAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.IgnoreQueryFilters(),
            item => item.Restore(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<int> PurgeDeletedAsync(
        DateTime deletedBefore,
        int batchSize,
        CancellationToken ct = default)
    {
        var expired = context.ContentItems
            .IgnoreQueryFilters()
            .Where(x => x.IsDeleted && x.DeletedAt < deletedBefore)
            .OrderBy(x => x.DeletedAt)
            .Take(batchSize);

        return await expired.ExecuteDeleteAsync(ct);
    }

    /// <summary>
    /// Loads everything the content holds
    /// </summary>
    /// <param name="query">Query of content</param>
    /// <returns>The query</returns>
    private static IQueryable<ContentItem> IncludeAll(
        IQueryable<ContentItem> query)
        => query
            .Include(x => x.Versions)
                .ThenInclude(x => x.Localizations)
            .Include(x => x.Publications)
            .Include(x => x.Contributors)
            .Include(x => x.Relationships)
            .Include(x => x.Taxonomies)
            .Include(x => x.Review)
            .AsSplitQuery();
}
