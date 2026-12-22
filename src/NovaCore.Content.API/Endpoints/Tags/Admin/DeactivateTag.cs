using NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class DeactivateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Deactivate Tag API",
        "",
        "## User story",
        "As a content manager, I disable a tag without deleting it.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tags/{id:guid}/deactivate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeactivateTaxonomyCommand(
                id,
                TaxonomyKind.Tag);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_DeactivateTag")
        .WithDisplayName("Deactivate Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
