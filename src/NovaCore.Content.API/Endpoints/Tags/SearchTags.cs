using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.SearchTaxonomies;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Tags;

public sealed class SearchTagsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/tags", async (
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
        .WithTags("Tags")
        .RequirePermissions(ContentPermissions.Taxonomy.View)
        .WithSummary("Content_SearchTags")
        .WithDisplayName("Search Tags API")
        .Produces<ApiResponse<PaginatedResult<TaxonomyDto>>>();
    }
}
