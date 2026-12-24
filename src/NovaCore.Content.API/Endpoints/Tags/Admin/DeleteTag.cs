using NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed class DeleteTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Tag API",
        "",
        "## User story",
        "As a content manager, I delete a tag.",
        "",
        "## Notes",
        "- Requires permission `content-service:taxonomies:manage`.",
        "- Route values: `id`.",
        "- A tag still used by content returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tags/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteTaxonomyCommand(
                id,
                TaxonomyKind.Tag);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_DeleteTag")
        .WithDisplayName("Delete Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
