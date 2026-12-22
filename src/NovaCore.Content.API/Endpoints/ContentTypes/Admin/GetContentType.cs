using NovaCore.Content.Application.Features.ContentTypes.DTOs;
using NovaCore.Content.Application.Features.ContentTypes.Queries.GetContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class GetContentTypeEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Content Type API",
        "",
        "## User story",
        "As a content type manager, I read a content type with its fields.",
        "",
        "## Notes",
        "- Requires permission `content-service:types:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/content-types/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetContentTypeQuery(id);
            var contentType = await sender.Send(query, ct);
            return ApiResponse<ContentTypeDto>.Ok(contentType);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.View)
        .WithSummary("Content_GetContentType")
        .WithDisplayName("Get Content Type API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ContentTypeDto>>();
    }
}
