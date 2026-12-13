using NovaCore.Content.Domain.ContentTypes.Enums;

namespace NovaCore.Content.Domain.ContentTypes;

public sealed class ContentFieldDefinition : BaseEntity<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>Type the field belongs to.</summary>
    public Guid ContentTypeId { get; private set; }
    /// <summary>Name of the value in the content fields.</summary>
    public ContentKey Key { get; private set; } = null!;
    /// <summary>Label shown to editors.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Help for editors.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Kind of value.</summary>
    public ContentFieldType FieldType { get; private set; }
    /// <summary>Whether content must fill the field.</summary>
    public bool IsRequired { get; private set; }
    /// <summary>Position in the editor.</summary>
    public int DisplayOrder { get; private set; }

    private ContentFieldDefinition()
    {
    }

    #region Definition

    // Shape of one value; key and kind are fixed once created.

    /// <summary>
    /// Creates a field.
    /// </summary>
    /// <param name="contentTypeId">Content type id</param>
    /// <param name="key">Key</param>
    /// <param name="fieldType">Kind of value</param>
    /// <returns>The field, still unnamed</returns>
    internal static ContentFieldDefinition Create(
        Guid contentTypeId,
        ContentKey key,
        ContentFieldType fieldType)
    {
        return new ContentFieldDefinition
        {
            Id = Guid.CreateVersion7(),
            ContentTypeId = contentTypeId,
            Key = key,
            FieldType = fieldType,
        };
    }

    /// <summary>
    /// Replaces the editable settings.
    /// </summary>
    /// <param name="name">Label</param>
    /// <param name="description">Help text</param>
    /// <param name="isRequired">Is required</param>
    /// <param name="displayOrder">Position</param>
    internal void Update(
        string name,
        string? description,
        bool isRequired,
        int displayOrder)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Field name");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Field description");
        IsRequired = isRequired;
        DisplayOrder = displayOrder;
    }

    #endregion
}
