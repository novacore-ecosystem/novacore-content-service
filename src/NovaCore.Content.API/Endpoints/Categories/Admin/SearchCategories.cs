using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class SearchCategoriesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Categories API",
        "",
        "## User story",
        "As a content manager, I search categories by text.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:view`.",
        "- `page` starts at 1, default 1; `pageSize` default 20.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/categories", async (
            [FromQuery] string? text,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new SearchTaxonomiesQuery(
                TaxonomyKind.Category,
                text,
                page ?? 1,
                pageSize ?? 20);
            var categories = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<TaxonomyDto>>.Ok(categories);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.View)
        .WithSummary("Content_SearchCategories")
        .WithDisplayName("Search Categories API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<TaxonomyDto>>>();
    }
}
