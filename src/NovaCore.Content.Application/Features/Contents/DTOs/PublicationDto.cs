namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record PublicationDto(
    Guid Id,
    Guid VersionId,
    PublicationStatus Status,
    DateTime? ScheduledAt,
    DateTime? PublishedAt,
    DateTime? UnpublishedAt,
    DateTime? ExpiresAt)
{
    /// <summary>
    /// Maps a release.
    /// </summary>
    /// <param name="publication">Release</param>
    /// <returns>The DTO</returns>
    public static PublicationDto From(ContentPublication publication)
        => new(
            publication.Id,
            publication.VersionId,
            publication.Status,
            publication.ScheduledAt,
            publication.PublishedAt,
            publication.UnpublishedAt,
            publication.ExpiresAt);
}
