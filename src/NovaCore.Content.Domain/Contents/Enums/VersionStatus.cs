namespace NovaCore.Content.Domain.Contents.Enums;

public enum VersionStatus : byte
{
    /// <summary>Being written.</summary>
    Draft = 1,
    /// <summary>Waiting for a reviewer.</summary>
    InReview = 2,
    /// <summary>Accepted by a reviewer.</summary>
    Approved = 3,
    /// <summary>Returned to the writer.</summary>
    Rejected = 4,
    /// <summary>Has been live; no longer editable.</summary>
    Published = 5,
}
