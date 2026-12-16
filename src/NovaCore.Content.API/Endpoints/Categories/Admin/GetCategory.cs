using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Categories.Admin;

public sealed class GetCategoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/categories/{id:guid}",
                async (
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
            .Produces<ApiResponse<TaxonomyDto>>();
    }
}
