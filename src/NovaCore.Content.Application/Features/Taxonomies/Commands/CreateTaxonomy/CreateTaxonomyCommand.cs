namespace NovaCore.Content.Application.Features.Taxonomies.Commands.CreateTaxonomy;

public sealed record CreateTaxonomyCommand(
    TaxonomyKind Kind,
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder) : ICommand<Guid>;
