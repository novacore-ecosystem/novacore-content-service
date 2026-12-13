namespace NovaCore.Content.Application.Features.ContentTypes.Commands.UpdateContentField;

public sealed record UpdateContentFieldCommand(
    Guid ContentTypeId,
    Guid FieldId,
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder) : ICommand;
