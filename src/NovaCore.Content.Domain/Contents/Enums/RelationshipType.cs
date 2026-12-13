namespace NovaCore.Content.Domain.Contents.Enums;

public enum RelationshipType : byte
{
    /// <summary>Another content item.</summary>
    RelatedContent = 1,
    /// <summary>A product.</summary>
    RelatedProduct = 2,
    /// <summary>A media file.</summary>
    RelatedAsset = 3,
    /// <summary>Any other source.</summary>
    Reference = 4,
}
