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
        "As a user with the right permission, I can create content type.",
        "",
        "## Notes",
        "- Requires permission `content-type:manage`.",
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
