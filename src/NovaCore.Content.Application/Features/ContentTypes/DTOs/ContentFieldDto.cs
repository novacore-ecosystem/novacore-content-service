namespace NovaCore.Content.Application.Features.ContentTypes.DTOs;

public sealed record ContentFieldDto(
    Guid Id,
    string Key,
    string Name,
    string Description,
    ContentFieldType FieldType,
    bool IsRequired,
    int DisplayOrder)
{
    /// <summary>
    /// Maps a field.
    /// </summary>
    /// <param name="field">Field</param>
    /// <returns>The DTO</returns>
    public static ContentFieldDto From(ContentFieldDefinition field)
        => new(
            field.Id,
            field.Key.Value,
            field.Name,
            field.Description,
            field.FieldType,
            field.IsRequired,
            field.DisplayOrder);
}
