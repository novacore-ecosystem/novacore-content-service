using NovaCore.Content.Application.Common.Permissions;
using NovaCore.Content.Application.Features.Contents.Commands.AddContentRelationship;
using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.API.Endpoints.Contents.Admin;

public sealed record AddContentRelationshipRequest(
    RelationshipType Type,
    Guid TargetId);

public sealed class AddContentRelationshipEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/contents/{id:guid}/relationships",
                async (
                    [FromRoute] Guid id,
                    [FromBody] AddContentRelationshipRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new AddContentRelationshipCommand(
                        id,
                        request.Type,
                        request.TargetId);
                    var relationshipId = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(relationshipId);
                })
            .WithTags("Contents (Admin)")
            .RequirePermissions(ContentPermissions.Content.Manage)
            .WithSummary("Content_AddContentRelationship")
            .WithDisplayName("Add Content Relationship API")
            .Produces<ApiResponse<Guid>>();
    }
}
