namespace NovaCore.Content.Application.Features.Contents.Commands.UpdateContentDetails;

public sealed record UpdateContentDetailsCommand(
    Guid Id,
    string Slug,
    ContentVisibility Visibility,
    Guid AuthorId,
    string? ThumbnailUrl) : ICommand;
