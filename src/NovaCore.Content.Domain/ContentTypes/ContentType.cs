using NovaCore.Content.Domain.ContentTypes.Enums;

namespace NovaCore.Content.Domain.ContentTypes;

public sealed class ContentType : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>Stable key callers use.</summary>
    public ContentKey Key { get; private set; } = null!;
    /// <summary>Label shown to editors.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the type is for.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Whether new content can use the type.</summary>
    public ContentTypeStatus Status { get; private set; }
    /// <summary>Whether the service ships the type.</summary>
    public bool IsSystem { get; private set; }
    /// <summary>Raised by every change of the fields.</summary>
    public int SchemaVersion { get; private set; }
    /// <summary>Extra values content of this type carries.</summary>
    public ICollection<ContentFieldDefinition> Fields { get; private set; } = [];

    private ContentType()
    {
    }

    #region Definition

    // Identity, labels and availability of the type.

    /// <summary>
    /// Creates an active type.
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="isSystem">Is shipped with the service</param>
    /// <returns>The type</returns>
    public static ContentType Create(
        ContentKey key,
        string name,
        string? description,
        bool isSystem = false)
    {
        var contentType = new ContentType
        {
            Id = Guid.CreateVersion7(),
            Key = key,
            Status = ContentTypeStatus.Active,
            IsSystem = isSystem,
            SchemaVersion = 1,
        };
        contentType.Rename(name, description);

        return contentType;
    }

    /// <summary>
    /// Replaces the labels.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    public void Rename(string name, string? description)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Content type name");
        Description = Guard.Optional(
            description,
            MaxDescriptionLength,
            "Content type description");
    }

    /// <summary>
    /// Lets new content use the type.
    /// </summary>
    public void Activate()
    {
        Status = ContentTypeStatus.Active;
    }

    /// <summary>
    /// Keeps new content from using the type.
    /// </summary>
    public void Deactivate()
    {
        if (IsSystem)
            throw ExceptionFactory.InvalidState("A system content type cannot be deactivated.");

        Status = ContentTypeStatus.Inactive;
    }

    #endregion

    #region Fields

    // Extra values of the type; every change raises the schema version.

    /// <summary>
    /// Adds a field.
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="name">Label</param>
    /// <param name="description">Help text</param>
    /// <param name="fieldType">Kind of value</param>
    /// <param name="isRequired">Is required</param>
    /// <param name="displayOrder">Position</param>
    /// <returns>The field</returns>
    public ContentFieldDefinition AddField(
        ContentKey key,
        string name,
        string? description,
        ContentFieldType fieldType,
        bool isRequired,
        int displayOrder)
    {
        if (Fields.Any(x => x.Key == key))
            throw ExceptionFactory.Duplicate($"The type already has a field '{key}'.");

        var field = ContentFieldDefinition.Create(
            Id,
            key,
            fieldType);
        field.Update(
            name,
            description,
            isRequired,
            displayOrder);
        Fields.Add(field);
        SchemaVersion++;

        return field;
    }

    /// <summary>
    /// Changes the settings of a field.
    /// </summary>
    /// <param name="fieldId">Field id</param>
    /// <param name="name">Label</param>
    /// <param name="description">Help text</param>
    /// <param name="isRequired">Is required</param>
    /// <param name="displayOrder">Position</param>
    public void UpdateField(
        Guid fieldId,
        string name,
        string? description,
        bool isRequired,
        int displayOrder)
    {
        var field = GetField(fieldId);
        field.Update(
            name,
            description,
            isRequired,
            displayOrder);
        SchemaVersion++;
    }

    /// <summary>
    /// Drops a field.
    /// </summary>
    /// <param name="fieldId">Field id</param>
    public void RemoveField(Guid fieldId)
    {
        var field = GetField(fieldId);
        Fields.Remove(field);
        SchemaVersion++;
    }

    /// <summary>
    /// Finds a field of this type.
    /// </summary>
    /// <param name="fieldId">Field id</param>
    /// <returns>The field</returns>
    private ContentFieldDefinition GetField(Guid fieldId)
        => Fields.FirstOrDefault(x => x.Id == fieldId)
            ?? throw ExceptionFactory.EntityNotFound<ContentFieldDefinition>(fieldId);

    #endregion
}
