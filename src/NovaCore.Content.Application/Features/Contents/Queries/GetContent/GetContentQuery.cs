using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetContent;

public sealed record GetContentQuery(Guid Id) : IQuery<ContentDto>;
