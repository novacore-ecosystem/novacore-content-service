namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ContentVersionSummaryDto(
    Guid Id,
    int Number,
    VersionStatus Status,
    Guid CreatedBy,
    DateTime CreatedAt,
    string[] Cultures)
{
    /// <summary>
    /// Maps a version without its text.
    /// </summary>
    /// <param name="version">Version</param>
    /// <returns>The DTO</returns>
    public static ContentVersionSummaryDto From(ContentVersion version)
    {
        var cultures = version.Localizations
            .Select(x => x.Culture.Value)
            .Order()
            .ToArray();

        return new ContentVersionSummaryDto(
            version.Id,
            version.Number,
            version.Status,
            version.CreatedBy,
            version.CreatedAt,
            cultures);
    }
}
