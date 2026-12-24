using NovaCore.Content.Application.Features.Embeds.Commands.DeleteEmbedTemplate;

namespace NovaCore.Content.API.Endpoints.Embeds.Admin;

public sealed class DeleteEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Embed Template API",
        "",
        "## User story",
        "As a content manager, I delete a template I no longer use.",
        "",
        "## Notes",
        "- Requires permission `content-service:contents:manage`.",
        "- Route values: `id`. The default template cannot be deleted (400); pick another default first.",
        "- Embeds that still use the deleted code fall back to the default.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/embed-templates/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteEmbedTemplateCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok();
        })
        .WithTags("Embed Templates (Admin)")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_DeleteEmbedTemplate")
        .WithDisplayName("Delete Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
