using NovaCore.Content.Application.Abstractions.Persistence.Taxonomies;
using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.GetCategoryTree;

public sealed class GetCategoryTreeHandler(
    ITaxonomyReadService taxonomyReadService) : IQueryHandler<GetCategoryTreeQuery, IReadOnlyList<CategoryNodeDto>>
{
    public async Task<IReadOnlyList<CategoryNodeDto>> Handle(
        GetCategoryTreeQuery request,
        CancellationToken ct = default)
    {
        var categories = await taxonomyReadService.ListAsync(
            TaxonomyKind.Category,
            ct);
        var children = categories.ToLookup(x => x.ParentId);

        return ToNodes(children, parentId: null);
    }

    /// <summary>
    /// Builds the branches below a category
    /// </summary>
    /// <param name="children">Categories by parent</param>
    /// <param name="parentId">Category above, null for the top</param>
    /// <returns>A collection of nodes</returns>
    private static List<CategoryNodeDto> ToNodes(
        ILookup<Guid?, Taxonomy> children,
        Guid? parentId)
        => children[parentId]
            .Select(x => new CategoryNodeDto(
                TaxonomyDto.From(x),
                ToNodes(children, x.Id)))
            .ToList();
}
