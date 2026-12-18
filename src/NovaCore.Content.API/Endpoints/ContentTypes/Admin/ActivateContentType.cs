using NovaCore.Content.Application.Features.ContentTypes.Commands.ActivateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class ActivateContentTypeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Activate Content Type API",
        "",
        "## User story",
        "As a user with the right permission, I can activate content type.",
        "",
        "## Notes",
        "- Requires permission `content-type:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/content-types/{id:guid}/activate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ActivateContentTypeCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_ActivateContentType")
        .WithDisplayName("Activate Content Type API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
