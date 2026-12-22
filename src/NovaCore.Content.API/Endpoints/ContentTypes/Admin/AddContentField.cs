using NovaCore.Content.Application.Features.ContentTypes.Commands.AddContentField;
using NovaCore.Content.Domain.ContentTypes.Enums;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record AddContentFieldRequest(
    string Key,
    ContentFieldType FieldType,
    string Name,
    string? Description,
    bool IsRequired,
    int DisplayOrder);

public sealed class AddContentFieldEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Add Content Field API",
        "",
        "## User story",
        "As a content type manager, I add a custom field to a content type.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:manage`.",
        "- Route values: `id`.",
        "- `key` names the field inside the content's `fields` JSON.",
        "",
        "## Values",
        "- `fieldType`: `Text` | `LongText` | `RichText` | `Number` | `Decimal` | `Boolean` | `Date` | `DateTime` | `Url` | `Reference` | `MultiReference` | `Asset` | `MultiAsset` | `Json`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/content-types/{id:guid}/fields", async (
            [FromRoute] Guid id,
            [FromBody] AddContentFieldRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new AddContentFieldCommand(
                id,
                request.Key,
                request.FieldType,
                request.Name,
                request.Description,
                request.IsRequired,
                request.DisplayOrder);
            var fieldId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(fieldId);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_AddContentField")
        .WithDisplayName("Add Content Field API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
