using NovaCore.Content.Application.Features.Contents.Commands.DeleteContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class DeleteContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Content API",
        "",
        "## User story",
        "As a user with the right permission, I can delete content.",
        "",
        "## Notes",
        "- Requires permission `content:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/contents/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteContentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_DeleteContent")
        .WithDisplayName("Delete Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
