using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class GetCategoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Category API",
        "",
        "## User story",
        "As a user with the right permission, I can get category.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/categories/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTaxonomyQuery(
                id,
                TaxonomyKind.Category);
            var category = await sender.Send(query, ct);
            return ApiResponse<TaxonomyDto>.Ok(category);
        })
        .WithTags("Categories (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.View)
        .WithSummary("Content_GetCategory")
        .WithDisplayName("Get Category API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TaxonomyDto>>();
    }
}
