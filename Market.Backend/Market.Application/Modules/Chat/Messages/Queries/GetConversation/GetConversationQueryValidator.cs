namespace Market.Application.Modules.Chat.Messages.Queries.GetConversation;

public sealed class GetConversationQueryValidator : AbstractValidator<GetConversationQuery>
{
    public GetConversationQueryValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be a positive value.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
