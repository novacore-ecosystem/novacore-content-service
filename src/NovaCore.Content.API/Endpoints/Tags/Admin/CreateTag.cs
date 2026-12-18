using NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;

namespace NovaCore.Content.API.Endpoints.Tags.Admin;

public sealed record CreateTagRequest(
    string Slug,
    string Name,
    string? Description);

public sealed class CreateTagEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tag API",
        "",
        "## User story",
        "As a user with the right permission, I can create tag.",
        "",
        "## Notes",
        "- Requires permission `content-taxonomy:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tags", async (
            [FromBody] CreateTagRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTaxonomyCommand(
                TaxonomyKind.Tag,
                request.Slug,
                request.Name,
                request.Description,
                null,
                0);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tags (Admin)")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_CreateTag")
        .WithDisplayName("Create Tag API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
