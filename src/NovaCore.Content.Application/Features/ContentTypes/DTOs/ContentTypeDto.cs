namespace NovaCore.Content.Application.Features.ContentTypes.DTOs;

public sealed record ContentTypeDto(
    Guid Id,
    string Key,
    string Name,
    string Description,
    ContentTypeStatus Status,
    bool IsSystem,
    int SchemaVersion,
    ContentFieldDto[] Fields)
{
    /// <summary>
    /// Maps a content type.
    /// </summary>
    /// <param name="contentType">Content type</param>
    /// <returns>The DTO</returns>
    public static ContentTypeDto From(ContentType contentType)
    {
        var fields = contentType.Fields
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Name)
            .Select(ContentFieldDto.From)
            .ToArray();

        return new ContentTypeDto(
            contentType.Id,
            contentType.Key.Value,
            contentType.Name,
            contentType.Description,
            contentType.Status,
            contentType.IsSystem,
            contentType.SchemaVersion,
            fields);
    }
}
