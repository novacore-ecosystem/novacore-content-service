using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.DTOs;
using NovaCore.Content.Application.Features.Contents.Queries.GetContent;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed class GetContentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/contents/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetContentQuery(id);
                    var content = await sender.Send(query, ct);
                    return ApiResponse<ContentDto>.Ok(content);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.View)
            .WithSummary("Content_GetContent")
            .WithDisplayName("Get Content API")
            .Produces<ApiResponse<ContentDto>>();
    }
}
