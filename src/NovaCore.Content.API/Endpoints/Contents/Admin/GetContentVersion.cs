using NovaCore.Content.Application.Features.Contents.DTOs;
using NovaCore.Content.Application.Features.Contents.Queries.GetContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class GetContentVersionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Content Version API",
        "",
        "## User story",
        "As a content manager, I read one version of a content item.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:view`.",
        "- Route values: `id`, `versionId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/contents/{id:guid}/versions/{versionId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid versionId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetContentVersionQuery(
                id,
                versionId);
            var version = await sender.Send(query, ct);
            return ApiResponse<ContentVersionDto>.Ok(version);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.View)
        .WithSummary("Content_GetContentVersion")
        .WithDisplayName("Get Content Version API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ContentVersionDto>>();
    }
}
