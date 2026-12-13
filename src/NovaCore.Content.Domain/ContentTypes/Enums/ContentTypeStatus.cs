namespace NovaCore.Content.Domain.ContentTypes.Enums;

public enum ContentTypeStatus : byte
{
    /// <summary>New content can use the type.</summary>
    Active = 1,
    /// <summary>Kept for existing content only.</summary>
    Inactive = 2,
}
