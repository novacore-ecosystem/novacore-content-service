using NovaCore.Content.Application.Features.Contents.DTOs;
using NovaCore.Content.Application.Features.Contents.Queries.SearchContents;
using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class SearchContentsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Contents API",
        "",
        "## User story",
        "As a user with the right permission, I can search contents.",
        "",
        "## Notes",
        "- Requires permission `content:view`.",
        "",
        "## Values",
        "- `status`: `Draft` | `Published` | `Unpublished` | `Archived`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/contents", async (
            [FromQuery] ContentStatus? status,
            [FromQuery] string? typeKey,
            [FromQuery] string? text,
            [FromQuery] Guid? categoryId,
            [FromQuery] Guid[]? tagIds,
            [FromQuery] Guid? authorId,
            [FromQuery] Guid? productId,
            [FromQuery] string? culture,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchContentsQuery(
                typeKey,
                status,
                text,
                categoryId,
                tagIds,
                authorId,
                productId,
                PublishedOnly: false,
                culture,
                page ?? 1,
                pageSize ?? 20);
            var contents = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<ContentListItemDto>>.Ok(contents);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.View)
        .WithSummary("Content_SearchContents")
        .WithDisplayName("Search Contents API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ContentListItemDto>>>();
    }
}
