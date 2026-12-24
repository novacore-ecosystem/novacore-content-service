using System.Text.Json;

using NovaCore.Content.Application.Features.Contents.Commands.SaveContentLocalization;
using NovaCore.Content.Domain.Contents.ValueObjects;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record SaveContentLocalizationRequest(
    string Culture,
    string Title,
    string? Summary,
    JsonElement? Body,
    JsonElement? Fields,
    SeoMetadata? Seo);

public sealed class SaveContentLocalizationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Save Content Localization API",
        "",
        "## User story",
        "As an author, I add or replace the text of one language in a version.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`, `versionId`.",
        "- `culture` is a language code such as `en` or `vi`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/contents/{id:guid}/versions/{versionId:guid}/localizations", async (
            [FromRoute] Guid id,
            [FromRoute] Guid versionId,
            [FromBody] SaveContentLocalizationRequest request,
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
            var command = new SaveContentLocalizationCommand(
                id,
                versionId,
                text);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_SaveContentLocalization")
        .WithDisplayName("Save Content Localization API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
