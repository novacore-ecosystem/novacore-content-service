using NovaCore.Content.Application.Features.Embeds.Commands.SetDefaultEmbedTemplate;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed class SetDefaultEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Default Embed Template API",
        "",
        "## User story",
        "As a content manager, I choose the template an unknown code falls back to.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`. The previous default of the module loses the mark.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/embed-templates/{id:guid}/default", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetDefaultEmbedTemplateCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_SetDefaultEmbedTemplate")
        .WithDisplayName("Set Default Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
