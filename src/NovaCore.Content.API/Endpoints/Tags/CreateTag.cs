using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;
using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.API.Endpoints.Tags;

public sealed record CreateTagRequest(
    string Slug,
    string Name,
    string? Description);

public sealed class CreateTagEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/tags", async (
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
        .WithTags("Tags")
        .RequirePermissions(ContentPermissions.Taxonomy.Manage)
        .WithSummary("Content_CreateTag")
        .WithDisplayName("Create Tag API")
        .Produces<ApiResponse<Guid>>();
    }
}
