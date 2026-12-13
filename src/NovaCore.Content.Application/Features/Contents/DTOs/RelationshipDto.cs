namespace NovaCore.Content.Application.Features.Contents.DTOs;

public sealed record RelationshipDto(
    Guid Id,
    RelationshipType Type,
    Guid TargetId)
{
    /// <summary>
    /// Maps a link.
    /// </summary>
    /// <param name="relationship">Link</param>
    /// <returns>The DTO</returns>
    public static RelationshipDto From(ContentRelationship relationship)
        => new(
            relationship.Id,
            relationship.Type,
            relationship.TargetId);
}
