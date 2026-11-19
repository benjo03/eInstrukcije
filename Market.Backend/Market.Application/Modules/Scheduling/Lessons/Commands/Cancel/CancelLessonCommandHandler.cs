using Market.Application.Common.Time;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.Cancel;

public sealed class CancelLessonCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock, TimeProvider clock)
    : IRequestHandler<CancelLessonCommand, Unit>
{
    public async Task<Unit> Handle(CancelLessonCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var lesson = await ctx.Lessons
            .Include(x => x.Tutor)
            .Include(x => x.Student)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Lesson (ID={request.Id}) was not found.");

        // Ownership (professor item 4): the tutor or the student of the lesson, or an admin.
        bool allowed = currentUser.IsAdmin
                       || lesson.Tutor.UserId == userId
                       || lesson.Student.UserId == userId;

        if (!allowed)
            throw new MarketForbiddenException("This lesson does not belong to you.");

        if (lesson.Status != LessonStatus.Scheduled)
            throw new MarketBusinessRuleException("lesson.cancel.notScheduled", "Only a scheduled lesson can be cancelled.");

        if (lesson.StartTime <= localClock.Now)
            throw new MarketBusinessRuleException("lesson.cancel.started", "A lesson that has already started cannot be cancelled.");

        // TODO (Reservation step, D9): also cancel / reject the reservation of this lesson here.
        lesson.Status = LessonStatus.Cancelled;
        lesson.CancelledAtUtc = clock.GetUtcNow().UtcDateTime;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
