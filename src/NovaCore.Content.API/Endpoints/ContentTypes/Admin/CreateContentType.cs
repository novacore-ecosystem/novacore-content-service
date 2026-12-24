using NovaCore.Content.Application.Features.ContentTypes.Commands.CreateContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed record CreateContentTypeRequest(
    string Key,
    string Name,
    string? Description);

public sealed class CreateContentTypeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Content Type API",
        "",
        "## User story",
        "As a content type manager, I define a new kind of content, such as an article or a product review.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:manage`.",
        "- `key` is unique (409 when used).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/content-types", async (
            [FromBody] CreateContentTypeRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateContentTypeCommand(
                request.Key,
                request.Name,
                request.Description);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.Manage)
        .WithSummary("Content_CreateContentType")
        .WithDisplayName("Create Content Type API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
