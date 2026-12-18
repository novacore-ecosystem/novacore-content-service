using NovaCore.Content.Application.Features.Contents.Commands.RestoreContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class RestoreContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Restore Content API",
        "",
        "## User story",
        "As a user with the right permission, I can restore content.",
        "",
        "## Notes",
        "- Requires permission `content:manage`.",
        "- Route values: `id`.",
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
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_RestoreContent")
        .WithDisplayName("Restore Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
