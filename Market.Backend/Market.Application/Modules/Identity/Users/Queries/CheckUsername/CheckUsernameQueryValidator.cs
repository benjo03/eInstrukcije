namespace Market.Application.Modules.Identity.Users.Queries.CheckUsername;

public sealed class CheckUsernameQueryValidator : AbstractValidator<CheckUsernameQuery>
{
    public CheckUsernameQueryValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MaximumLength(MarketUserEntity.Constraints.UsernameMaxLength)
            .WithMessage($"Username can be up to {MarketUserEntity.Constraints.UsernameMaxLength} characters long.");
    }
}
