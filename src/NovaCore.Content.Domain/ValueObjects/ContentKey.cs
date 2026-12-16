using NovaCore.Content.Domain.RegexPatterns;

namespace NovaCore.Content.Domain.ValueObjects;

public sealed class ContentKey : StringValueObject
{
    /// <summary>Longest key</summary>
    public const int MaxLength = 100;

    private ContentKey(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a key, lowercased
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The key</returns>
    public static ContentKey Create(string? value)
    {
        if (!IsValid(value))
            throw ExceptionFactory.InvalidFormat($"Key must be lowercase segments of at most {MaxLength} characters.");

        return new ContentKey(Normalize(value!));
    }

    /// <summary>
    /// Whether the text can be a key
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>True when usable</returns>
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = Normalize(value);

        return normalized.Length <= MaxLength && KeyPattern.Value()
            .IsMatch(normalized);
    }

    /// <summary>
    /// Trims and lowercases
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The normalized text</returns>
    private static string Normalize(
        string value) => value.Trim().ToLowerInvariant();
}
