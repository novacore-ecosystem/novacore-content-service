namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record ContentVersionDto(
    Guid Id,
    int Number,
    VersionStatus Status,
    Guid CreatedBy,
    DateTime CreatedAt,
    LocalizationDto[] Localizations)
{
    /// <summary>
    /// Maps a version with its text.
    /// </summary>
    /// <param name="version">Version</param>
    /// <returns>The DTO</returns>
    public static ContentVersionDto From(ContentVersion version)
    {
        var localizations = version.Localizations
            .OrderBy(x => x.Culture.Value)
            .Select(LocalizationDto.From)
            .ToArray();

        return new ContentVersionDto(
            version.Id,
            version.Number,
            version.Status,
            version.CreatedBy,
            version.CreatedAt,
            localizations);
    }
}
