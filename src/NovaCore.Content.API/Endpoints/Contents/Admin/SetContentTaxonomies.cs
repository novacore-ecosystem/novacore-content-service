using NovaCore.Content.Application.Features.Contents.Commands.SetContentTaxonomies;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record SetContentTaxonomiesRequest(Guid[] TaxonomyIds);

public sealed class SetContentTaxonomiesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Content Taxonomies API",
        "",
        "## User story",
        "As a content manager, I set the categories and tags of a content item.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`.",
        "- Send the full list of ids; it replaces the previous one.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/taxonomies", async (
            [FromRoute] Guid id,
            [FromBody] SetContentTaxonomiesRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetContentTaxonomiesCommand(
                id,
                request.TaxonomyIds);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_SetContentTaxonomies")
        .WithDisplayName("Set Content Taxonomies API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
