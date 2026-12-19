namespace NovaCore.Content.Application.Features.Contents.Commands.CreateContent;

public sealed record CreateContentCommand(
    string TypeKey,
    string Slug,
    ContentVisibility Visibility,
    string? ThumbnailUrl,
    LocalizedContent Text,
    Guid[]? TaxonomyIds,
    ReviewVerdict? Review) : ICommand<Guid>;
