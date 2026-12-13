namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ContributorDto(
    Guid UserId,
    ContributorRole Role)
{
    /// <summary>
    /// Maps a contributor.
    /// </summary>
    /// <param name="contributor">Contributor</param>
    /// <returns>The DTO</returns>
    public static ContributorDto From(ContentContributor contributor)
        => new(contributor.UserId, contributor.Role);
}
