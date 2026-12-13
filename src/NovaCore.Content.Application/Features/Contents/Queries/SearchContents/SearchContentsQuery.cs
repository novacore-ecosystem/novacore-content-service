using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.SearchContents;

public sealed record SearchContentsQuery(
    string? TypeKey,
    ContentStatus? Status,
    string? Text,
    Guid? CategoryId,
    Guid[]? TagIds,
    Guid? AuthorId,
    Guid? ProductId,
    bool PublishedOnly,
    string? Culture,
    int Page,
    int PageSize) : IQuery<PaginatedResult<ContentListItemDto>>;
