using NovaCore.Content.Application.Features.ContentTypes.DTOs;

namespace NovaCore.Content.Application.Features.ContentTypes.Queries.ListContentTypes;

public sealed record ListContentTypesQuery : IQuery<IReadOnlyList<ContentTypeDto>>;
