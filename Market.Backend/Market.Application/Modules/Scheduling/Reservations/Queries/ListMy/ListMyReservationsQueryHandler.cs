using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Reservations.Shared;

namespace Market.Application.Modules.Scheduling.Reservations.Queries.ListMy;

public sealed class ListMyReservationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock clock)
    : IRequestHandler<ListMyReservationsQuery, PageResult<ReservationListItemDto>>
{
    public async Task<PageResult<ReservationListItemDto>> Handle(ListMyReservationsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var q = ctx.Reservations.AsNoTracking();

        // The role comes from the token and the ownership filter joins on the user id (professor item 4).
        bool forTutor;
        if (currentUser.IsTutor)
        {
            forTutor = true;
            q = q.Where(x => x.Tutor.UserId == userId);
        }
        else if (currentUser.IsStudent)
        {
            forTutor = false;
            q = q.Where(x => x.Student.UserId == userId);
        }
        else
        {
            throw new MarketForbiddenException("Only tutors and students have reservations.");
        }

        var now = clock.Now;

        q = ReservationListHelper.ApplyFilters(
            q, forTutor, request.Search, request.Status, request.SubjectId, request.Mode,
            request.DateFrom, request.DateTo, request.Upcoming, now);

        var projected = ReservationListHelper.SortAndProject(q, forTutor, request.SortBy, request.SortDir, now);

        return await PageResult<ReservationListItemDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
