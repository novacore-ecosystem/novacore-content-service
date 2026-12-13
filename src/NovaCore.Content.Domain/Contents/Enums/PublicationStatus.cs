namespace NovaCore.Content.Domain.Contents.Enums;

public enum PublicationStatus : byte
{
    /// <summary>Waiting for its time.</summary>
    Scheduled = 1,
    /// <summary>Live now.</summary>
    Published = 2,
    /// <summary>Taken back or replaced.</summary>
    Unpublished = 3,
    /// <summary>Ended by its expiry time.</summary>
    Expired = 4,
    /// <summary>Called off before going live.</summary>
    Cancelled = 5,
}
