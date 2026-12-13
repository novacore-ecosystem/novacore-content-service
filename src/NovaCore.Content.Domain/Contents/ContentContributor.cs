using NovaCore.Content.Domain.Contents.Enums;

namespace NovaCore.Content.Domain.Contents;

public sealed class ContentContributor : BaseEntity<Guid>, IAuditable
{
    /// <summary>Content item worked on.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>Account that took part.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Part the account played.</summary>
    public ContributorRole Role { get; private set; }

    private ContentContributor()
    {
    }

    /// <summary>
    /// Creates a contributor.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <param name="userId">Account id</param>
    /// <param name="role">Role</param>
    /// <returns>The contributor</returns>
    internal static ContentContributor Create(
        Guid contentItemId,
        Guid userId,
        ContributorRole role)
    {
        return new ContentContributor
        {
            Id = Guid.CreateVersion7(),
            ContentItemId = contentItemId,
            UserId = userId,
            Role = role,
        };
    }
}
