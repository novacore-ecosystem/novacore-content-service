using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.RemoveContentRelationship;

namespace NovaCore.Content.API.Endpoints.Contents;

public sealed class RemoveContentRelationshipEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/contents/{id:guid}/relationships/{relationshipId:guid}", async (
            [FromRoute] Guid id,
            [FromRoute] Guid relationshipId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveContentRelationshipCommand(
                id,
                relationshipId);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Contents")
        .RequirePermissions(ContentPermissions.Content.Manage)
        .WithSummary("Content_RemoveContentRelationship")
        .WithDisplayName("Remove Content Relationship API")
        .Produces<ApiResponse<bool>>();
    }
}
