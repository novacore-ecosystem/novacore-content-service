namespace NovaCore.Content.Application.Features.Taxonomies.Commands.UpdateTaxonomy;

public sealed record UpdateTaxonomyCommand(
    Guid Id,
    TaxonomyKind Kind,
    string Slug,
    string Name,
    string? Description,
    Guid? ParentId,
    int SortOrder) : ICommand;
