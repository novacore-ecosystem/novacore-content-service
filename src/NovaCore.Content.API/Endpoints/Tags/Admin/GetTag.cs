using NovaCore.Content.Application.Features.Taxonomies.DTOs;
using NovaCore.Content.Application.Features.Taxonomies.Queries.GetTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class GetTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tag API",
        "",
        "## User story",
        "As a user with the right permission, I can get tag.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tags/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TaxonomyDto>>();
    }
}
