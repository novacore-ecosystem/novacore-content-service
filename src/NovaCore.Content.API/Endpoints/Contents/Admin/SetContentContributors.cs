using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.SetContentContributors;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record SetContentContributorsRequest(
    ContributorInput[] Contributors);

public sealed class SetContentContributorsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/contents/{id:guid}/contributors",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetContentContributorsRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetContentContributorsCommand(
                        id,
                        request.Contributors);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_SetContentContributors")
            .WithDisplayName("Set Content Contributors API")
            .Produces<ApiResponse<bool>>();
    }
}
