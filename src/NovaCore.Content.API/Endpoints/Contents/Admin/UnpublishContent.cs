using NovaCore.Content.Application.Features.Contents.Commands.UnpublishContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class UnpublishContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Unpublish Content API",
        "",
        "## User story",
        "As a publisher, I withdraw published content.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:publish`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/unpublish", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UnpublishContentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Publish)
        .WithSummary("Content_UnpublishContent")
        .WithDisplayName("Unpublish Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
