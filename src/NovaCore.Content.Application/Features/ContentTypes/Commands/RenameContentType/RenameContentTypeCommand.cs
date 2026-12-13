namespace NovaCore.Content.Application.Features.ContentTypes.Commands.RenameContentType;

public sealed record RenameContentTypeCommand(
    Guid Id,
    string Name,
    string? Description) : ICommand;
