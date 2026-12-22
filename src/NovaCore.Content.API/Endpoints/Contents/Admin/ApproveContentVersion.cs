using NovaCore.Content.Application.Features.Contents.Commands.ApproveContentVersion;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class ApproveContentVersionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Approve Content Version API",
        "",
        "## User story",
        "As a publisher, I approve a version that was submitted for review.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:publish`.",
        "- Route values: `id`, `versionId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/versions/{versionId:guid}/approve", async (
            [FromRoute] Guid id,
            [FromRoute] Guid versionId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ApproveContentVersionCommand(
                id,
                versionId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Publish)
        .WithSummary("Content_ApproveContentVersion")
        .WithDisplayName("Approve Content Version API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
