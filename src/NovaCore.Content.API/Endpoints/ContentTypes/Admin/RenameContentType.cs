using NovaCore.Content.Application.Features.ContentTypes.Commands.RenameContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record RenameContentTypeRequest(
    string Name,
    string? Description);

public sealed class RenameContentTypeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rename Content Type API",
        "",
        "## User story",
        "As a content type manager, I change the name and description of a content type.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/content-types/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] RenameContentTypeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameContentTypeCommand(
                id,
                request.Name,
                request.Description);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_RenameContentType")
        .WithDisplayName("Rename Content Type API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
