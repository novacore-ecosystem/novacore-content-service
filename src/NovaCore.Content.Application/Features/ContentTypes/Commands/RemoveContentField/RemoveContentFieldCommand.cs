namespace NovaCore.Content.Application.Features.ContentTypes.Commands.RemoveContentField;

public sealed record RemoveContentFieldCommand(
    Guid ContentTypeId,
    Guid FieldId) : ICommand;
