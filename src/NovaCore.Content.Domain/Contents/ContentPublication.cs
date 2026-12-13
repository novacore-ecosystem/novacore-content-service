using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentPublication : BaseEntity<Guid>, IAuditable
{
    /// <summary>Content item released.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>Edition released.</summary>
    public Guid VersionId { get; private set; }
    /// <summary>State of the release.</summary>
    public PublicationStatus Status { get; private set; }
    /// <summary>Planned release time.</summary>
    public DateTime? ScheduledAt { get; private set; }
    /// <summary>Actual release time.</summary>
    public DateTime? PublishedAt { get; private set; }
    /// <summary>When the release ended.</summary>
    public DateTime? UnpublishedAt { get; private set; }
    /// <summary>Planned end of the release.</summary>
    public DateTime? ExpiresAt { get; private set; }

    private ContentPublication()
    {
    }

    #region Release

    // History of one release of an edition.

    /// <summary>
    /// Creates a release waiting for its time.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <param name="versionId">Version id</param>
    /// <param name="scheduledAt">Release time</param>
    /// <param name="expiresAt">End time</param>
    /// <returns>The publication</returns>
    internal static ContentPublication Schedule(
        Guid contentItemId,
        Guid versionId,
        DateTime scheduledAt,
        DateTime? expiresAt)
    {
        if (expiresAt <= scheduledAt)
            throw ExceptionFactory.InvalidRange("The expiry must be after the release.");

        return new ContentPublication
        {
            Id = Guid.CreateVersion7(),
            ContentItemId = contentItemId,
            VersionId = versionId,
            Status = PublicationStatus.Scheduled,
            ScheduledAt = scheduledAt,
            ExpiresAt = expiresAt,
        };
    }

    /// <summary>
    /// Makes the release live.
    /// </summary>
    /// <param name="now">Current time</param>
    internal void GoLive(DateTime now)
    {
        Status = PublicationStatus.Published;
        PublishedAt = now;
    }

    /// <summary>
    /// Ends a live release.
    /// </summary>
    /// <param name="status">Why it ended</param>
    /// <param name="now">Current time</param>
    internal void End(
        PublicationStatus status,
        DateTime now)
    {
        Status = status;
        UnpublishedAt = now;
    }

    /// <summary>
    /// Calls off a release that has not gone live.
    /// </summary>
    internal void Cancel()
    {
        Status = PublicationStatus.Cancelled;
    }

    #endregion
}
