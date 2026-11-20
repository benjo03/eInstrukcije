namespace Market.Application.Modules.Chat.Messages.Queries.ListConversations;

public sealed class ListConversationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListConversationsQuery, PageResult<ConversationDto>>
{
    public async Task<PageResult<ConversationDto>> Handle(ListConversationsQuery request, CancellationToken ct)
    {
        var me = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // Last message per other user: GROUP BY in SQL, MAX(Id) (ids grow with time). Nothing is loaded in memory.
        var lastIds = ctx.Messages.AsNoTracking()
            .Where(m => m.SenderUserId == me || m.ReceiverUserId == me)
            .GroupBy(m => m.SenderUserId == me ? m.ReceiverUserId : m.SenderUserId)
            .Select(g => new { OtherUserId = g.Key, LastId = g.Max(m => m.Id) });

        var q = from l in lastIds
                join m in ctx.Messages.AsNoTracking() on l.LastId equals m.Id
                join u in ctx.Users.AsNoTracking() on l.OtherUserId equals u.Id
                select new { Message = m, User = u };

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            q = q.Where(x => (x.User.Firstname + " " + x.User.Lastname).Contains(s)
                             || x.Message.Content.Contains(s));
        }

        var projected = q
            .OrderByDescending(x => x.Message.Id)
            .Select(x => new ConversationDto
            {
                UserId = x.User.Id,
                FullName = x.User.Firstname + " " + x.User.Lastname,
                ProfileImageUrl = x.User.ProfileImageUrl,
                Role = x.User.IsAdmin ? "Admin" : x.User.IsTutor ? "Tutor" : "Student",
                LastMessageId = x.Message.Id,
                LastMessage = x.Message.Content,
                LastMessageSenderUserId = x.Message.SenderUserId,
                LastMessageAtUtc = x.Message.CreatedAtUtc,
                UnreadCount = ctx.Messages.Count(c =>
                    c.SenderUserId == x.User.Id && c.ReceiverUserId == me && !c.IsRead)
            });

        return await PageResult<ConversationDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
