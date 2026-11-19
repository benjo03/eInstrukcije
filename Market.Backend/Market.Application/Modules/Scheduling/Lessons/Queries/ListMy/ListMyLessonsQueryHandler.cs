using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListMy;

public sealed class ListMyLessonsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock clock)
    : IRequestHandler<ListMyLessonsQuery, PageResult<LessonListItemDto>>
{
    public async Task<PageResult<LessonListItemDto>> Handle(ListMyLessonsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var q = ctx.Lessons.AsNoTracking();

        // The role comes from the token. The ownership filter joins on the user id, so no extra lookup query is needed.
        if (currentUser.IsTutor)
            q = q.Where(x => x.Tutor.UserId == userId);
        else if (currentUser.IsStudent)
            q = q.Where(x => x.Student.UserId == userId);
        else
            throw new MarketForbiddenException("Only tutors and students have lessons.");

        q = LessonListHelper.ApplyFilters(
            q, request.Search, request.SubjectId, request.Status, request.Mode,
            request.From, request.To, request.Upcoming, clock.Now);

        var projected = LessonListHelper.SortAndProject(q, request.SortBy, request.SortDir);

        return await PageResult<LessonListItemDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
