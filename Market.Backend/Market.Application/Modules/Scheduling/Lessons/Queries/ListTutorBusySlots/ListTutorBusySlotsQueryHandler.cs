using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListTutorBusySlots;

public sealed class ListTutorBusySlotsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListTutorBusySlotsQuery, PageResult<ListTutorBusySlotsQueryDto>>
{
    public async Task<PageResult<ListTutorBusySlotsQueryDto>> Handle(ListTutorBusySlotsQuery request, CancellationToken ct)
    {
        if (!await ctx.Tutors.AnyAsync(x => x.Id == request.TutorId, ct))
            throw new MarketNotFoundException($"Tutor (ID={request.TutorId}) was not found.");

        var start = request.From.ToDateTime(TimeOnly.MinValue);
        var endExclusive = request.To.AddDays(1).ToDateTime(TimeOnly.MinValue);

        // Only Scheduled lessons block a slot (same as the overlap check when booking).
        var q = ctx.Lessons
            .AsNoTracking()
            .Where(x => x.TutorId == request.TutorId
                        && x.Status == LessonStatus.Scheduled
                        && x.StartTime < endExclusive && x.EndTime > start)
            .OrderBy(x => x.StartTime)
            .ThenBy(x => x.Id)
            .Select(x => new ListTutorBusySlotsQueryDto { StartTime = x.StartTime, EndTime = x.EndTime });

        return await PageResult<ListTutorBusySlotsQueryDto>.FromQueryableAsync(q, request.Paging, ct);
    }
}
