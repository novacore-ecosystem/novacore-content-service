using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.ContentTypes.DTOs;
using NovaCore.Content.Application.Features.ContentTypes.Queries.GetContentType;

namespace NovaCore.Content.API.Endpoints.ContentTypes;

public sealed class GetContentTypeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/content-types/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetContentTypeQuery(id);
            var contentType = await sender.Send(query, ct);
            return ApiResponse<ContentTypeDto>.Ok(contentType);
        })
        .WithTags("ContentTypes")
        .RequirePermissions(ContentPermissions.ContentType.View)
        .WithSummary("Content_GetContentType")
        .WithDisplayName("Get Content Type API")
        .Produces<ApiResponse<ContentTypeDto>>();
    }
}
