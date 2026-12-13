namespace NovaCore.Content.Application.Abstractions.Persistence.ContentTypes;

public sealed record NewContentField(
    ContentKey Key,
    ContentFieldType FieldType,
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);

public sealed record ContentFieldChange(
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);
