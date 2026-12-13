namespace NovaCore.Content.Application.Features.Taxonomies.Commands.ActivateTaxonomy;

public sealed record ActivateTaxonomyCommand(
    Guid Id,
    TaxonomyKind Kind) : ICommand;
