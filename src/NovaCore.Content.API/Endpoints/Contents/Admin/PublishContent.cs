using NovaCore.Content.Application.Features.Contents.Commands.PublishContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record PublishContentRequest(
    Guid VersionId,
    DateTime? ExpiresAt);

public sealed class PublishContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Publish Content API",
        "",
        "## User story",
        "As a publisher, I publish an approved version now.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:publish`.",
        "- Route values: `id`.",
        "- `expiresAt` is optional; the content is withdrawn at that time.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/publish", async (
            [FromRoute] Guid id,
            [FromBody] PublishContentRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PublishContentCommand(
                id,
                request.VersionId,
                request.ExpiresAt);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Publish)
        .WithSummary("Content_PublishContent")
        .WithDisplayName("Publish Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
