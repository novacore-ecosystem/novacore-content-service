using NovaCore.Content.Application.Features.Contents.DTOs;
using NovaCore.Content.Application.Features.Contents.Queries.SearchContents;
using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.API.Endpoints.Public;

public sealed class ListPublishedContentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/public/contents",
                async (
                    [FromQuery] string? typeKey,
                    [FromQuery] string? text,
                    [FromQuery] Guid? categoryId,
                    [FromQuery] Guid[]? tagIds,
                    [FromQuery] Guid? authorId,
                    [FromQuery] Guid? productId,
                    [FromQuery] string? culture,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new SearchContentsQuery(
                        typeKey,
                        ContentStatus.Published,
                        text,
                        categoryId,
                        tagIds,
                        authorId,
                        productId,
                        PublishedOnly: true,
                        culture,
                        page ?? 1,
                        pageSize ?? 20);
                    var contents = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<ContentListItemDto>>.Ok(contents);
                })
            .WithTags("Public")
            .AllowAnonymous()
            .WithSummary("Content_ListPublishedContents")
            .WithDisplayName("List Published Contents API")
            .Produces<ApiResponse<PaginatedResult<ContentListItemDto>>>();
    }
}
