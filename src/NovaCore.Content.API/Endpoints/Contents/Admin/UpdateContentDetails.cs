using NovaCore.Content.Application.Features.Contents.Commands.UpdateContentDetails;
using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record UpdateContentDetailsRequest(
    string Slug,
    ContentVisibility Visibility,
    Guid AuthorId,
    string? ThumbnailUrl);

public sealed class UpdateContentDetailsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Content Details API",
        "",
        "## User story",
        "As a content manager, I change slug, visibility, author or thumbnail of a content item.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`.",
        "- `slug` is unique (409 when used).",
        "",
        "## Values",
        "- `visibility`: `Public` | `Authenticated` | `Internal`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateContentDetailsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateContentDetailsCommand(
                id,
                request.Slug,
                request.Visibility,
                request.AuthorId,
                request.ThumbnailUrl);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_UpdateContentDetails")
        .WithDisplayName("Update Content Details API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
