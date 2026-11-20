namespace Market.Application.Modules.Chat.Messages.Commands.MarkRead;

public sealed class MarkMessagesReadCommandValidator : AbstractValidator<MarkMessagesReadCommand>
{
    public MarkMessagesReadCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be a positive value.");
    }
}
