namespace NovaCore.Content.Application.Common;

public static class ContentTermRules
{
    /// <summary>
    /// Refuses unknown terms and newly filed inactive ones.
    /// </summary>
    /// <param name="requested">Asked term ids</param>
    /// <param name="found">Terms that exist</param>
    /// <param name="held">Term ids the content already has</param>
    public static void EnsureUsable(
        IReadOnlyCollection<Guid> requested,
        IReadOnlyList<Taxonomy> found,
        IReadOnlySet<Guid> held)
    {
        var known = found.ToDictionary(x => x.Id);
        var unknown = requested.Any(x => !known.ContainsKey(x));
        if (unknown)
            throw new BadRequestException("A category or tag does not exist.");

        var inactive = found.Any(x => !x.IsActive && !held.Contains(x.Id));
        if (inactive)
            throw new BadRequestException("A category or tag is no longer active.");
    }
}
