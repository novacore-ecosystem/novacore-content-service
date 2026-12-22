using System.Text.Json;

using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Features.Contents.Commands.CreateContent;
using NovaCore.Content.Domain.Contents.Enums;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record CreateContentRequest(
    string TypeKey,
    string Slug,
    ContentVisibility Visibility,
    string? ThumbnailUrl,
    string Culture,
    string Title,
    string? Summary,
    JsonElement? Body,
    JsonElement? Fields,
    SeoMetadata? Seo,
    Guid[]? TaxonomyIds,
    ReviewVerdict? Review);

public sealed class CreateContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Content API",
        "",
        "## User story",
        "As an author, I create a content item with its first version and first language.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- `typeKey` must name an active content type. `slug` is unique (409 when used). `body` and `fields` are free JSON.",
        "- Only a product review carries `review`; any other type with `review` returns 400.",
        "- Requires a signed-in user, who becomes the author.",
        "",
        "## Values",
        "- `visibility`: `Public` | `Authenticated` | `Internal`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/contents", async (
            [FromBody] CreateContentRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var text = new LocalizedContent(
                request.Culture,
                request.Title,
                request.Summary,
                request.Body?.GetRawText() ?? string.Empty,
                request.Fields?.GetRawText(),
                request.Seo);
            var command = new CreateContentCommand(
                request.TypeKey,
                request.Slug,
                request.Visibility,
                request.ThumbnailUrl,
                text,
                request.TaxonomyIds,
                request.Review);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_CreateContent")
        .WithDisplayName("Create Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
