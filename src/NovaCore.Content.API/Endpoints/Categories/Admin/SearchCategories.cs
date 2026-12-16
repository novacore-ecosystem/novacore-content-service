using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class SearchCategoriesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/categories",
                async (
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
            .Produces<ApiResponse<PaginatedResult<TaxonomyDto>>>();
    }
}
