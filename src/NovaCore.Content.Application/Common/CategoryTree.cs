namespace NovaCore.Content.Application.Common;

public static class CategoryTree
{
    /// <summary>
    /// Whether placing a category under a parent would close a loop.
    /// </summary>
    /// <param name="categories">Every category</param>
    /// <param name="categoryId">Category being moved</param>
    /// <param name="parentId">New parent</param>
    /// <returns>True when the parent is the category or below it</returns>
    public static bool WouldLoop(
        IReadOnlyList<Taxonomy> categories,
        Guid categoryId,
        Guid parentId)
    {
        var parents = categories.ToDictionary(x => x.Id, x => x.ParentId);
        var visited = new HashSet<Guid>();
        Guid? current = parentId;
        while (current is not null && visited.Add(current.Value))
        {
            if (current == categoryId)
                return true;

            current = parents.GetValueOrDefault(current.Value);
        }

        return false;
    }

    /// <summary>
    /// Lists a category together with everything below it.
    /// </summary>
    /// <param name="categories">Every category</param>
    /// <param name="categoryId">Category at the top</param>
    /// <returns>A collection of ids</returns>
    public static IReadOnlyList<Guid> SelfAndBelow(
        IReadOnlyList<Taxonomy> categories,
        Guid categoryId)
    {
        var children = categories.ToLookup(x => x.ParentId, x => x.Id);
        var found = new HashSet<Guid> { categoryId };
        var pending = new Queue<Guid>([categoryId]);
        while (pending.TryDequeue(out var current))
        {
            var added = children[current]
                .Where(found.Add)
                .ToList();
            foreach (var id in added)
                pending.Enqueue(id);
        }

        return [.. found];
    }
}
