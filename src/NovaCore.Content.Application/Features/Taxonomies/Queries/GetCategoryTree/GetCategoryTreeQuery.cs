using NovaCore.Content.Application.Features.Taxonomies.DTOs;

namespace NovaCore.Content.Application.Features.Taxonomies.Queries.GetCategoryTree;

public sealed record GetCategoryTreeQuery : IQuery<IReadOnlyList<CategoryNodeDto>>;
