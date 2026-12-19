namespace NovaCore.Content.Application.Abstractions.Persistence.Contents;

public sealed record ContentDetails(
    ContentSlug Slug,
    ContentVisibility Visibility,
    Guid AuthorId,
    string? ThumbnailUrl);

public sealed record ReviewVerdict(
    Guid ProductId,
    decimal? Rating,
    IReadOnlyList<string>? Pros,
    IReadOnlyList<string>? Cons);
