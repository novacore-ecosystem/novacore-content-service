using NovaCore.Content.Application.Features.Taxonomies.Commands.ActivateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class ActivateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Activate Tag API",
        "",
        "## User story",
        "As a user with the right permission, I can activate tag.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tags/{id:guid}/activate", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ActivateTaxonomyCommand(
                id,
                TaxonomyKind.Tag);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_ActivateTag")
        .WithDisplayName("Activate Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
