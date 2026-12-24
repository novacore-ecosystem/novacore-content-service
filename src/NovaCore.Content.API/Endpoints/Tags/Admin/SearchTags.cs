using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class SearchTagsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Tags API",
        "",
        "## User story",
        "As a content manager, I search tags by text.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:view`.",
        "- `page` starts at 1, default 1; `pageSize` default 20.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tags", async (
            [FromQuery] string? text,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchTaxonomiesQuery(
                TaxonomyKind.Tag,
                text,
                page ?? 1,
                pageSize ?? 20);
            var tags = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<TaxonomyDto>>.Ok(tags);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.View)
        .WithSummary("Content_SearchTags")
        .WithDisplayName("Search Tags API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<TaxonomyDto>>>();
    }
}
