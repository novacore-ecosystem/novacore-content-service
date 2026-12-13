namespace NovaCore.Content.Application.Features.Taxonomies.Commands.DeleteTaxonomy;

public sealed record DeleteTaxonomyCommand(
    Guid Id,
    TaxonomyKind Kind) : ICommand;
