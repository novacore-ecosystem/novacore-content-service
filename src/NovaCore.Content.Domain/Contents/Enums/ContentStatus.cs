namespace NovaCore.Content.Domain.Contents.Enums;

public enum ContentStatus : byte
{
    /// <summary>Never published.</summary>
    Draft = 1,
    /// <summary>Visible to readers.</summary>
    Published = 2,
    /// <summary>Taken back from readers.</summary>
    Unpublished = 3,
    /// <summary>Closed for good.</summary>
    Archived = 4,
}
