using NovaCore.Content.Application.Features.Contents.DTOs;

namespace NovaCore.Content.Application.Features.Contents.Queries.GetContentVersion;

public sealed record GetContentVersionQuery(
    Guid Id,
    Guid VersionId) : IQuery<ContentVersionDto>;
