namespace NovaCore.Content.Domain.ContentTypes.Enums;

public enum ContentFieldType : byte
{
    /// <summary>Single line of text.</summary>
    Text = 1,
    /// <summary>Several lines of text.</summary>
    LongText = 2,
    /// <summary>Formatted text.</summary>
    RichText = 3,
    /// <summary>Whole number.</summary>
    Number = 4,
    /// <summary>Number with fraction.</summary>
    Decimal = 5,
    /// <summary>True or false.</summary>
    Boolean = 6,
    /// <summary>Calendar date.</summary>
    Date = 7,
    /// <summary>Date with time.</summary>
    DateTime = 8,
    /// <summary>Web address.</summary>
    Url = 9,
    /// <summary>Id of another record.</summary>
    Reference = 10,
    /// <summary>Ids of other records.</summary>
    MultiReference = 11,
    /// <summary>Address or key of a media file.</summary>
    Asset = 12,
    /// <summary>Addresses or keys of media files.</summary>
    MultiAsset = 13,
    /// <summary>Free JSON value.</summary>
    Json = 14,
}
