using NovaCore.Content.Application.Abstractions.Persistence.Contents;
using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.SetProductReview;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record SetProductReviewRequest(
    Guid ProductId,
    decimal? Rating,
    IReadOnlyList<string>? Pros,
    IReadOnlyList<string>? Cons);

public sealed class SetProductReviewEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/review",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetProductReviewRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var verdict = new ReviewVerdict(
                        request.ProductId,
                        request.Rating,
                        request.Pros,
                        request.Cons);
                    var command = new SetProductReviewCommand(
                        id,
                        verdict);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_SetProductReview")
            .WithDisplayName("Set Product Review API")
            .Produces<ApiResponse<bool>>();
    }
}
