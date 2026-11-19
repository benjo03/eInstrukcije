using Market.Application.Common.Time;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.UpdateStatus;

public sealed class UpdateLessonStatusCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock)
    : IRequestHandler<UpdateLessonStatusCommand, Unit>
{
    public async Task<Unit> Handle(UpdateLessonStatusCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var lesson = await ctx.Lessons
            .Include(x => x.Tutor)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Lesson (ID={request.Id}) was not found.");

        // Only the tutor of the lesson or an admin (a student, or another tutor, gets 403).
        if (!currentUser.IsAdmin && lesson.Tutor.UserId != userId)
            throw new MarketForbiddenException("This lesson does not belong to you.");

        if (lesson.Status != LessonStatus.Scheduled)
            throw new MarketBusinessRuleException("lesson.status.notScheduled", "Only a scheduled lesson can be marked as held or missed.");

        // Answer 4: only an approved (or paid) lesson can be marked, never one the tutor has not accepted.
        var reservationStatus = await ctx.Reservations
            .Where(x => x.LessonId == lesson.Id)
            .Select(x => (ReservationStatus?)x.Status)
            .FirstOrDefaultAsync(ct);

        if (reservationStatus is not (ReservationStatus.Approved or ReservationStatus.Paid))
            throw new MarketBusinessRuleException("lesson.status.notApproved", "Only a lesson with an approved reservation can be marked as held or missed.");

        // Wall-clock comparison in Europe/Sarajevo (D17).
        if (lesson.EndTime > localClock.Now)
            throw new MarketBusinessRuleException("lesson.status.notEnded", "A lesson can only be marked after its end time has passed.");

        lesson.Status = request.Status;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
