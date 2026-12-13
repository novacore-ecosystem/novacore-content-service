using NovaCore.Content.Application.Features.ContentTypes.DTOs;

namespace NovaCore.Content.Application.Features.ContentTypes.Queries.GetContentType;

public sealed record GetContentTypeQuery(Guid Id) : IQuery<ContentTypeDto>;
