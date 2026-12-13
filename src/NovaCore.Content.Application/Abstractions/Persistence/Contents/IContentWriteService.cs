namespace NovaCore.Content.Application.Abstractions.Persistence.Contents;

public interface IContentWriteService
{
    /// <summary>
    /// Saves new content.
    /// </summary>
    /// <param name="item">Content</param>
    Task AddAsync(
        ContentItem item,
        CancellationToken ct = default);

    /// <summary>
    /// Changes address, readers, author and cover.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="details">New values</param>
    Task UpdateDetailsAsync(
        Guid id,
        ContentDetails details,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the categories and tags.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="taxonomyIds">Term ids</param>
    Task SetTaxonomiesAsync(
        Guid id,
        IReadOnlyCollection<Guid> taxonomyIds,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the contributors.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="contributors">Accounts with their roles</param>
    Task SetContributorsAsync(
        Guid id,
        IReadOnlyCollection<(Guid UserId, ContributorRole Role)> contributors,
        CancellationToken ct = default);

    /// <summary>
    /// Links a target.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="type">Kind of target</param>
    /// <param name="targetId">Target id</param>
    /// <returns>Id of the link</returns>
    Task<Guid> AddRelationshipAsync(
        Guid id,
        RelationshipType type,
        Guid targetId,
        CancellationToken ct = default);

    /// <summary>
    /// Drops a link.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="relationshipId">Link id</param>
    Task RemoveRelationshipAsync(
        Guid id,
        Guid relationshipId,
        CancellationToken ct = default);

    /// <summary>
    /// Sets the reviewed product and its verdict.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="verdict">Verdict</param>
    Task SetReviewAsync(
        Guid id,
        ReviewVerdict verdict,
        CancellationToken ct = default);

    /// <summary>
    /// Starts a new draft from an edition.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="sourceVersionId">Edition to copy, null for the current one</param>
    /// <param name="createdBy">Creator</param>
    /// <returns>Id of the version</returns>
    Task<Guid> CreateVersionAsync(
        Guid id,
        Guid? sourceVersionId,
        Guid createdBy,
        CancellationToken ct = default);

    /// <summary>
    /// Adds or replaces the text of a language.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    /// <param name="content">Text of the language</param>
    Task SaveLocalizationAsync(
        Guid id,
        Guid versionId,
        LocalizedContent content,
        CancellationToken ct = default);

    /// <summary>
    /// Asks for review of an edition.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    Task SubmitVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default);

    /// <summary>
    /// Accepts an edition.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    Task ApproveVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default);

    /// <summary>
    /// Returns an edition to the writer.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    Task RejectVersionAsync(
        Guid id,
        Guid versionId,
        CancellationToken ct = default);

    /// <summary>
    /// Releases an edition now.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    /// <param name="expiresAt">End time</param>
    /// <returns>The content after the release</returns>
    Task<ContentItem> PublishAsync(
        Guid id,
        Guid versionId,
        DateTime? expiresAt,
        CancellationToken ct = default);

    /// <summary>
    /// Plans the release of an edition.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <param name="versionId">Version id</param>
    /// <param name="scheduledAt">Release time</param>
    /// <param name="expiresAt">End time</param>
    Task ScheduleAsync(
        Guid id,
        Guid versionId,
        DateTime scheduledAt,
        DateTime? expiresAt,
        CancellationToken ct = default);

    /// <summary>
    /// Calls off planned releases.
    /// </summary>
    /// <param name="id">Content id</param>
    Task CancelScheduleAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Applies the planned release and expiry that are due.
    /// </summary>
    /// <param name="id">Content id</param>
    /// <returns>The content when something went live, else null</returns>
    Task<ContentItem?> ApplyDueAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Takes published content back.
    /// </summary>
    /// <param name="id">Content id</param>
    Task UnpublishAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Closes content for good.
    /// </summary>
    /// <param name="id">Content id</param>
    Task ArchiveAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Hides content from every read.
    /// </summary>
    /// <param name="id">Content id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Brings deleted content back.
    /// </summary>
    /// <param name="id">Content id</param>
    Task RestoreAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Removes for good what was deleted before the time.
    /// </summary>
    /// <param name="deletedBefore">Oldest deletion kept</param>
    /// <param name="batchSize">Most rows removed</param>
    /// <returns>Removed rows</returns>
    Task<int> PurgeDeletedAsync(
        DateTime deletedBefore,
        int batchSize,
        CancellationToken ct = default);
}
