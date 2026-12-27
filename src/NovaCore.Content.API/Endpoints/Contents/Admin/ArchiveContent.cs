using NovaCore.Content.Application.Features.Contents.Commands.ArchiveContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class ArchiveContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Archive Content API",
        "",
        "## User story",
        "As a content manager, I archive a content item.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:archive`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/archive", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ArchiveContentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Archive)
        .WithSummary("Content_ArchiveContent")
        .WithDisplayName("Archive Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
