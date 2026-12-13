namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentTaxonomies;

public sealed record SetContentTaxonomiesCommand(
    Guid Id,
    Guid[] TaxonomyIds) : ICommand;
