namespace NovaCore.Content.Domain.Contents.Enums;

public enum ContentVisibility : byte
{
    /// <summary>Everyone.</summary>
    Public = 1,
    /// <summary>Signed in accounts.</summary>
    Authenticated = 2,
    /// <summary>Staff who manage content.</summary>
    Internal = 3,
}
