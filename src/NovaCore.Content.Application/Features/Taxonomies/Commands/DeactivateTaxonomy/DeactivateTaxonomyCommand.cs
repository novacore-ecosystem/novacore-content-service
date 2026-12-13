namespace NovaCore.Content.Application.Features.Taxonomies.Commands.DeactivateTaxonomy;

public sealed record DeactivateTaxonomyCommand(
    Guid Id,
    TaxonomyKind Kind) : ICommand;
