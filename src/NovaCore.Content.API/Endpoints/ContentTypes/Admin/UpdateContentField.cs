using NovaCore.Content.Application.Features.ContentTypes.Commands.UpdateContentField;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record UpdateContentFieldRequest(
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);

public sealed class UpdateContentFieldEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Content Field API",
        "",
        "## User story",
        "As a user with the right permission, I can update content field.",
        "",
        "## Notes",
        "- Requires permission `content-type:manage`.",
        "- Route values: `id`, `fieldId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/content-types/{id:guid}/fields/{fieldId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid fieldId,
            [FromBody] UpdateContentFieldRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateContentFieldCommand(
                id,
                fieldId,
                request.Name,
                request.Description,
                request.IsRequired,
                request.DisplayOrder);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_UpdateContentField")
        .WithDisplayName("Update Content Field API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
