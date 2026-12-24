using NovaCore.Content.Application.Features.ContentTypes.Commands.DeactivateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class DeactivateContentTypeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Deactivate Content Type API",
        "",
        "## User story",
        "As a content type manager, I disable a content type so no new content uses it.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/content-types/{id:guid}/deactivate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeactivateContentTypeCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_DeactivateContentType")
        .WithDisplayName("Deactivate Content Type API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
