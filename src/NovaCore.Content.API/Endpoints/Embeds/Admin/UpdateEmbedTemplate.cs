using NovaCore.Content.Application.Features.Embeds.Commands.UpdateEmbedTemplate;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed record UpdateEmbedTemplateRequest(
    string Name,
    string Settings);

public sealed class UpdateEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Embed Template API",
        "",
        "## User story",
        "As a content manager, I change the name and look of an embed template.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`. The code and module never change.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/embed-templates/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateEmbedTemplateRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateEmbedTemplateCommand(
                id,
                request.Name,
                request.Settings);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_UpdateEmbedTemplate")
        .WithDisplayName("Update Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
