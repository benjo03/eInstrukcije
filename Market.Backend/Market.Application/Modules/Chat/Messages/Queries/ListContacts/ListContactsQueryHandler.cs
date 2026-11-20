using Market.Application.Modules.Chat.Messages.Shared;

namespace Market.Application.Modules.Chat.Messages.Queries.ListContacts;

public sealed class ListContactsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListContactsQuery, PageResult<ContactDto>>
{
    public async Task<PageResult<ContactDto>> Handle(ListContactsQuery request, CancellationToken ct)
    {
        var me = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        // The other side of every open reservation of mine (a subquery, so the page and the count run in the database).
        var otherUserIds = ChatRules.OpenReservations(ctx.Reservations.AsNoTracking())
            .Where(r => r.Tutor.UserId == me || r.Student.UserId == me)
            .Select(r => r.Tutor.UserId == me ? r.Student.UserId : r.Tutor.UserId);

        var q = ctx.Users.AsNoTracking()
            .Where(u => u.IsEnabled && otherUserIds.Contains(u.Id));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim();
            q = q.Where(u => (u.Firstname + " " + u.Lastname).Contains(s));
        }

        var projected = q
            .OrderBy(u => u.Lastname).ThenBy(u => u.Firstname).ThenBy(u => u.Id)
            .Select(u => new ContactDto
            {
                UserId = u.Id,
                FullName = u.Firstname + " " + u.Lastname,
                ProfileImageUrl = u.ProfileImageUrl,
                Role = u.IsAdmin ? "Admin" : u.IsTutor ? "Tutor" : "Student"
            });

        return await PageResult<ContactDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
