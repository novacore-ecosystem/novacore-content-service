using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class GetTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/tags/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetTaxonomyQuery(
                        id,
                        TaxonomyKind.Tag);
                    var tag = await sender.Send(query, ct);
                    return ApiResponse<TaxonomyDto>.Ok(tag);
                })
            .WithTags("Tags (Admin)")
            .RequirePermissions(ContentPermissions.Taxonomy.View)
            .WithSummary("Content_GetTag")
            .WithDisplayName("Get Tag API")
            .Produces<ApiResponse<TaxonomyDto>>();
    }
}
