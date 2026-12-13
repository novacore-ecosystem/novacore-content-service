namespace NovaCore.Content.Domain.Contents.Enums;

public enum ContributorRole : byte
{
    /// <summary>Wrote the content.</summary>
    Author = 1,
    /// <summary>Edited the content.</summary>
    Editor = 2,
    /// <summary>Checked the content.</summary>
    Reviewer = 3,
    /// <summary>Released the content.</summary>
    Publisher = 4,
}
