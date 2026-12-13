using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentRelationship : BaseEntity<Guid>, IAuditable
{
    /// <summary>Content item that points.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>What the target is.</summary>
    public RelationshipType Type { get; private set; }
    /// <summary>Id of the target, owned elsewhere or here.</summary>
    public Guid TargetId { get; private set; }

    private ContentRelationship()
    {
    }

    /// <summary>
    /// Creates a relationship.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <param name="type">Kind of target</param>
    /// <param name="targetId">Target id</param>
    /// <returns>The relationship</returns>
    internal static ContentRelationship Create(
        Guid contentItemId,
        RelationshipType type,
        Guid targetId)
    {
        if (targetId == Guid.Empty)
            throw ExceptionFactory.RequiredField("The target cannot be empty.");

        return new ContentRelationship
        {
            Id = Guid.CreateVersion7(),
            ContentItemId = contentItemId,
            Type = type,
            TargetId = targetId,
        };
    }
}
