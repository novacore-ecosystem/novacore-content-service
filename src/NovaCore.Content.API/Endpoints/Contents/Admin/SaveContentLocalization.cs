using System.Text.Json;

using NovaCore.Content.Application.Common.Permissions;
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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/versions/{versionId:guid}/localizations",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
