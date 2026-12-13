namespace NovaCore.Content.Application.Features.ContentTypes.Commands.AddContentField;

public sealed record AddContentFieldCommand(
    Guid ContentTypeId,
    string Key,
    ContentFieldType FieldType,
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder) : ICommand<Guid>;
