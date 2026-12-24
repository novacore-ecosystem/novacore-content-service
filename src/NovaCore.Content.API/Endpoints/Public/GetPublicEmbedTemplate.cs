using NovaCore.Content.Application.Features.Embeds.DTOs;
using NovaCore.Content.Application.Features.Embeds.Queries.GetPublicEmbedTemplate;
using NovaCore.Content.Domain.Embeds.Enums;

namespace NovaCore.Content.API.Endpoints.Public;

public sealed class GetPublicEmbedTemplateEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Public Embed Template API",
        "",
        "## User story",
        "As an embedded module, I read the look picked by the code on my address.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Route values: `module`. Pass `code` to pick a template.",
        "- An empty or unknown code returns the default template of the module with `isFallback` true; a module without any template returns 404.",
        "",
        "## Values",
        "- `module`: `Chat` | `Login` | `Articles` | `Products`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/embed-templates/{module}", async (
            [FromRoute] EmbedModule module,
            [FromQuery] string? code,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPublicEmbedTemplateQuery(
                module,
                code);
            var template = await sender.Send(query, ct);
            return ApiResponse<PublicEmbedTemplateDto>.Ok(template);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Content_GetPublicEmbedTemplate")
        .WithDisplayName("Get Public Embed Template API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PublicEmbedTemplateDto>>();
    }
}
