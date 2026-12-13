namespace NovaCore.Content.Application.Abstractions.Persistence.Contents;

public sealed record ContentSearch(
    Guid? ContentTypeId = null,
    ContentStatus? Status = null,
    string? Text = null,
    IReadOnlyList<Guid>? CategoryIds = null,
    IReadOnlyList<Guid>? TagIds = null,
    Guid? AuthorId = null,
    Guid? ProductId = null,
    IReadOnlyList<ContentVisibility>? Visibilities = null,
    bool PublishedOnly = false);

public sealed record ContentTitle(
    string Culture,
    string Title,
    string Summary);

public sealed record ContentListRow(
    Guid Id,
    Guid ContentTypeId,
    string Slug,
    ContentStatus Status,
    ContentVisibility Visibility,
    Guid AuthorId,
    string ThumbnailUrl,
    DateTime? PublishedAt,
    DateTime UpdatedAt,
    Guid? ProductId,
    decimal? Rating,
    IReadOnlyList<ContentTitle> Titles);
