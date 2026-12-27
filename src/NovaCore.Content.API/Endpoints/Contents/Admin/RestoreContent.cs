using NovaCore.Content.Application.Features.Contents.Commands.RestoreContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class RestoreContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Restore Content API",
        "",
        "## User story",
        "As a content manager, I bring a deleted content item back.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:archive`.",
        "- Route values: `id`.",
        "- Returns 409 when its slug was taken in the meantime.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/restore", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RestoreContentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Archive)
        .WithSummary("Content_RestoreContent")
        .WithDisplayName("Restore Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
