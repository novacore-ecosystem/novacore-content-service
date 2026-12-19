using NovaCore.Content.Domain.Taxonomies.Enums;

namespace NovaCore.Content.Domain.Taxonomies;

public sealed class Taxonomy : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>Category or tag</summary>
    public TaxonomyKind Kind { get; private set; }
    /// <summary>Address of the term, unique per kind</summary>
    public TaxonomySlug Slug { get; private set; } = null!;
    /// <summary>Label shown to readers</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the term covers</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Category above, null at the top</summary>
    public Guid? ParentId { get; private set; }
    /// <summary>Position among siblings</summary>
    public int SortOrder { get; private set; }
    /// <summary>Whether content can be filed under the term</summary>
    public bool IsActive { get; private set; }

    private Taxonomy()
    {
    }

    #region Definition

    // Labels, position and availability of the term

    /// <summary>
    /// Creates an active term
    /// </summary>
    /// <param name="kind">Category or tag</param>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="parentId">Category above</param>
    /// <param name="sortOrder">Position</param>
    /// <returns>The term</returns>
    public static Taxonomy Create(
        TaxonomyKind kind,
        TaxonomySlug slug,
        string name,
        string? description = null,
        Guid? parentId = null,
        int sortOrder = 0)
    {
        var taxonomy = new Taxonomy
        {
            Id = Guid.CreateVersion7(),
            Kind = kind,
            IsActive = true,
        };
        taxonomy.Update(
            slug,
            name,
            description,
            sortOrder);
        taxonomy.MoveUnder(parentId);

        return taxonomy;
    }

    /// <summary>
    /// Replaces the labels and position
    /// </summary>
    /// <param name="slug">Slug</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="sortOrder">Position</param>
    public void Update(
        TaxonomySlug slug,
        string name,
        string? description,
        int sortOrder)
    {
        Slug = slug;
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Description");
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Places a category under another one
    /// </summary>
    /// <param name="parentId">Category above, null for the top</param>
    public void MoveUnder(Guid? parentId)
    {
        if (parentId is not null && Kind == TaxonomyKind.Tag)
            throw ExceptionFactory.InvalidState("Tags have no hierarchy.");

        if (parentId == Id)
            throw ExceptionFactory.InvalidState("A category cannot be its own parent.");

        ParentId = parentId;
    }

    /// <summary>
    /// Lets content be filed under the term
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Keeps new content from being filed under the term
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    #endregion
}
