namespace Market.Application.Modules.Chat.Messages.Commands.MarkRead;

public sealed class MarkMessagesReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IChatNotifier notifier)
    : IRequestHandler<MarkMessagesReadCommand, Unit>
{
    public async Task<Unit> Handle(MarkMessagesReadCommand request, CancellationToken ct)
    {
        var readerId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // Only messages addressed to the caller can be marked, so nobody can mark someone else's messages.
        var unread = await ctx.Messages
            .Where(x => x.SenderUserId == request.UserId && x.ReceiverUserId == readerId && !x.IsRead)
            .ToListAsync(ct);

        if (unread.Count == 0)
            return Unit.Value;

        foreach (var message in unread)
            message.IsRead = true;

        await ctx.SaveChangesAsync(ct);

        await notifier.MessagesReadAsync(readerId, request.UserId, ct);

        return Unit.Value;
    }
}
