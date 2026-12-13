namespace NovaCore.Content.Domain.Contents;

public sealed class ContentTaxonomyAssignment : BaseEntity
{
    /// <summary>Filed content item.</summary>
    public Guid ContentItemId { get; private set; }
    /// <summary>Category or tag.</summary>
    public Guid TaxonomyId { get; private set; }

    private ContentTaxonomyAssignment()
    {
    }

    /// <summary>
    /// Files a content item under a term.
    /// </summary>
    /// <param name="contentItemId">Content item id</param>
    /// <param name="taxonomyId">Term id</param>
    /// <returns>The assignment</returns>
    internal static ContentTaxonomyAssignment Create(
        Guid contentItemId,
        Guid taxonomyId)
    {
        return new ContentTaxonomyAssignment
        {
            ContentItemId = contentItemId,
            TaxonomyId = taxonomyId,
        };
    }
}
