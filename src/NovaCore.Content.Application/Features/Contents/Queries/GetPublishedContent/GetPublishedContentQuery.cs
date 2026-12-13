using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetPublishedContent;

public sealed record GetPublishedContentQuery(
    string TypeKey,
    string Slug,
    string? Culture) : IQuery<PublishedContentDto>;
