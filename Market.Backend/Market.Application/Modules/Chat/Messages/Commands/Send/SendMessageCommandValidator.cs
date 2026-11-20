using Market.Domain.Entities.Chat;

namespace Market.Application.Modules.Chat.Messages.Commands.Send;

public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.ReceiverUserId)
            .GreaterThan(0).WithMessage("ReceiverUserId must be a positive value.");

        RuleFor(x => x.Content)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Message is required.")
            .MaximumLength(MessageEntity.Constraints.ContentMaxLength)
            .WithMessage($"Message must be at most {MessageEntity.Constraints.ContentMaxLength} characters.");
    }
}
