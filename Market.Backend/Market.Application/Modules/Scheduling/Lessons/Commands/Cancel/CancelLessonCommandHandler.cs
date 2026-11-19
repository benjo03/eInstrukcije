using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.Cancel;

public sealed class CancelLessonCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock, TimeProvider clock,
    IReservationPaymentHook paymentHook)
    : IRequestHandler<CancelLessonCommand, Unit>
{
    public async Task<Unit> Handle(CancelLessonCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var lesson = await ctx.Lessons
            .Include(x => x.Tutor)
            .Include(x => x.Student)
            .Include(x => x.Reservation)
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

        var reservation = lesson.Reservation;

        // Money was paid: a refund is the Payment step's job, so refuse for now (answer 5) instead of orphaning the payment.
        if (reservation is { Status: ReservationStatus.Paid })
            throw new MarketBusinessRuleException("lesson.cancel.paid", "A paid lesson cannot be cancelled yet (refunds are not available).");

        var nowUtc = clock.GetUtcNow().UtcDateTime;
        ReservationRules.CancelLesson(lesson, nowUtc);

        // D9: the reservation follows the lesson. A tutor cancelling a Pending request is a rejection;
        // every other Pending or Approved reservation becomes Cancelled and the payment hook is told.
        if (reservation is { Status: ReservationStatus.Pending or ReservationStatus.Approved })
        {
            bool byTutor = !currentUser.IsAdmin && lesson.Tutor.UserId == userId;

            if (reservation.Status == ReservationStatus.Pending && byTutor)
            {
                reservation.Status = ReservationStatus.Rejected;
                reservation.RejectedAtUtc = nowUtc;
            }
            else
            {
                ReservationRules.Cancel(reservation, nowUtc);

                var reason = currentUser.IsAdmin ? ReservationCancelReason.CancelledByAdmin
                    : byTutor ? ReservationCancelReason.CancelledByTutor
                    : ReservationCancelReason.CancelledByStudent;

                await paymentHook.OnCancelledAsync(reservation, reason, ct);
            }
        }

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
