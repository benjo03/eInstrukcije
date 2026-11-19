using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.List;

public sealed class ListLessonsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListLessonsQuery, PageResult<LessonListItemDto>>
{
    public async Task<PageResult<LessonListItemDto>> Handle(ListLessonsQuery request, CancellationToken ct)
    {
        // Everything below stays an IQueryable: filtering, sorting and paging run in the database.
        var q = ctx.Lessons.AsNoTracking();

        if (request.TutorId is not null)
        {
            var tutorId = request.TutorId.Value;
            q = q.Where(x => x.TutorId == tutorId);
        }

        if (request.StudentId is not null)
        {
            var studentId = request.StudentId.Value;
            q = q.Where(x => x.StudentId == studentId);
        }

        q = LessonListHelper.ApplyFilters(
            q, request.Search, request.SubjectId, request.Status, request.Mode,
            request.DateFrom, request.DateTo, upcoming: null, nowLocal: default);

        var projected = LessonListHelper.SortAndProject(q, request.SortBy, request.SortDir);

        return await PageResult<LessonListItemDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
