namespace NovaCore.Content.Application.Common;

public static class ContentLanguages
{
    /// <summary>Language used when the asked one is missing.</summary>
    public const string Default = "en";

    /// <summary>
    /// Chooses the asked language, else the default one, else the first.
    /// </summary>
    /// <param name="texts">Texts per language</param>
    /// <param name="cultureOf">Language of a text</param>
    /// <param name="culture">Asked language</param>
    /// <returns>The text, or null when there is none</returns>
    public static T? Pick<T>(
        IEnumerable<T> texts,
        Func<T, string> cultureOf,
        string? culture)
        where T : class
    {
        var candidates = texts.ToList();

        return candidates.FirstOrDefault(x => cultureOf(x) == culture)
            ?? candidates.FirstOrDefault(x => cultureOf(x) == Default)
            ?? candidates.FirstOrDefault();
    }
}
