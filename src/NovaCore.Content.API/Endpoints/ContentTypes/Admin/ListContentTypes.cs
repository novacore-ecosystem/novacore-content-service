using NovaCore.Content.Application.Features.ContentTypes.DTOs;
using NovaCore.Content.Application.Features.ContentTypes.Queries.ListContentTypes;

namespace NovaCore.Content.API.Endpoints.ContentTypes.Admin;

public sealed class ListContentTypesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Content Types API",
        "",
        "## User story",
        "As a user with the right permission, I can list content types.",
        "",
        "## Notes",
        "- Requires permission `content-type:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/content-types", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListContentTypesQuery();
            var contentTypes = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<ContentTypeDto>>.Ok(contentTypes);
        })
        .WithTags("ContentTypes (Admin)")
        .RequirePermissions(ContentPermissions.ContentType.View)
        .WithSummary("Content_ListContentTypes")
        .WithDisplayName("List Content Types API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<ContentTypeDto>>>();
    }
}
