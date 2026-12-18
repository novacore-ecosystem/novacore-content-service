using NovaCore.Content.Application.Features.Contents.DTOs;
using NovaCore.Content.Application.Features.Contents.Queries.GetPublishedContent;

namespace NovaCore.Content.API.Endpoints.Public;

public sealed class GetPublishedContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Published Content API",
        "",
        "## User story",
        "As a user with the right permission, I can get published content.",
        "",
        "## Notes",
        "- Public endpoint.",
        "- Route values: `typeKey`, `slug`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/public/contents/{typeKey}/{slug}", async (
            [FromRoute] string typeKey,
            [FromRoute] string slug,
            [FromQuery] string? culture,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetPublishedContentQuery(
                typeKey,
                slug,
                culture);
            var content = await sender.Send(query, ct);
            return ApiResponse<PublishedContentDto>.Ok(content);
        })
        .WithTags("Public")
        .AllowAnonymous()
        .WithSummary("Content_GetPublishedContent")
        .WithDisplayName("Get Published Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PublishedContentDto>>();
    }
}
