namespace NovaCore.Content.Application.Features.Contents.Commands.SetContentContributors;

public sealed class SetContentContributorsValidator : AbstractValidator<SetContentContributorsCommand>
{
    public SetContentContributorsValidator()
    {
        RuleFor(x => x.Contributors)
            .NotNull()
            .WithMessage("Contributors are required; send an empty list to clear them.");
    }
}
