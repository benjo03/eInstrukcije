using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.Application.Modules.Chat.Messages.Queries.GetConversation;

public sealed class GetConversationQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetConversationQuery, PageResult<MessageDto>>
{
    public async Task<PageResult<MessageDto>> Handle(GetConversationQuery request, CancellationToken ct)
    {
        var me = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");
        var other = request.UserId;

        // Both sides of the pair are fixed here: the token's user and the route user. Nobody can read a conversation they are not in.
        var q = ctx.Messages.AsNoTracking()
            .Where(m => (m.SenderUserId == me && m.ReceiverUserId == other)
                        || (m.SenderUserId == other && m.ReceiverUserId == me));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            q = q.Where(m => m.Content.Contains(s));
        }

        var ordered = request.SortDir == "asc"
            ? q.OrderBy(m => m.Id)
            : q.OrderByDescending(m => m.Id);

        var projected = ordered.Select(m => new MessageDto
        {
            Id = m.Id,
            SenderUserId = m.SenderUserId,
            ReceiverUserId = m.ReceiverUserId,
            Content = m.Content,
            SentAtUtc = m.CreatedAtUtc,
            IsRead = m.IsRead
        });

        return await PageResult<MessageDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
