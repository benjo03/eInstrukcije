namespace Market.Application.Modules.Chat.Messages.Queries.GetUnreadCount;

public sealed class GetUnreadCountQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetUnreadCountQuery, UnreadCountDto>
{
    public async Task<UnreadCountDto> Handle(GetUnreadCountQuery request, CancellationToken ct)
    {
        var me = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var perSender = ctx.Messages.AsNoTracking()
            .Where(m => m.ReceiverUserId == me && !m.IsRead)
            .GroupBy(m => m.SenderUserId)
            .Select(g => new { Count = g.Count() });

        var total = await perSender.SumAsync(x => x.Count, ct);
        var conversations = await perSender.CountAsync(ct);

        return new UnreadCountDto { Total = total, Conversations = conversations };
    }
}
