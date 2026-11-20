using Market.Application.Modules.Chat.Messages.Shared;
using Market.Domain.Entities.Chat;

namespace Market.Application.Modules.Chat.Messages.Commands.Send;

public sealed class SendMessageCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IChatNotifier notifier)
    : IRequestHandler<SendMessageCommand, MessageDto>
{
    public async Task<MessageDto> Handle(SendMessageCommand request, CancellationToken ct)
    {
        var senderId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        if (request.ReceiverUserId == senderId)
            throw new MarketBusinessRuleException("chat.self", "You cannot send a message to yourself.");

        // Query filters hide deleted users, so a deleted or unknown receiver is a 404.
        var receiverExists = await ctx.Users.AnyAsync(x => x.Id == request.ReceiverUserId && x.IsEnabled, ct);
        if (!receiverExists)
            throw new MarketNotFoundException($"User (ID={request.ReceiverUserId}) was not found.");

        if (!await ChatRules.CanChatAsync(ctx, senderId, request.ReceiverUserId, ct))
            throw new MarketBusinessRuleException("chat.noReservation",
                "You can message this user only while you have a pending, approved or paid reservation with them.");

        var message = new MessageEntity
        {
            SenderUserId = senderId,
            ReceiverUserId = request.ReceiverUserId,
            Content = request.Content.Trim(),
            IsRead = false
        };

        ctx.Messages.Add(message);
        await ctx.SaveChangesAsync(ct);

        var dto = ChatRules.ToDto(message);

        // Saved first, pushed after: a failed push never loses the message (the notifier swallows its own errors).
        await notifier.MessageSentAsync(dto, ct);

        return dto;
    }
}
