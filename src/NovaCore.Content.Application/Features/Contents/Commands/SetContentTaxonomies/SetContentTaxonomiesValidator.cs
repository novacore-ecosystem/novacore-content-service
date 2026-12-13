namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentTaxonomies;

public sealed class SetContentTaxonomiesValidator : AbstractValidator<SetContentTaxonomiesCommand>
{
    public SetContentTaxonomiesValidator()
    {
        RuleFor(x => x.TaxonomyIds)
            .NotNull()
            .WithMessage("Taxonomy ids are required; send an empty list to clear them.");
    }
}
