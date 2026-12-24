using NovaCore.Content.Application.Features.ContentTypes.Commands.RemoveContentField;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class RemoveContentFieldEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Remove Content Field API",
        "",
        "## User story",
        "As a content type manager, I remove a field from a content type.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:manage`.",
        "- Route values: `id`, `fieldId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/content-types/{id:guid}/fields/{fieldId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid fieldId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveContentFieldCommand(
                id,
                fieldId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_RemoveContentField")
        .WithDisplayName("Remove Content Field API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
