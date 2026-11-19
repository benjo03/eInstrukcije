using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Commands.Approve;

public sealed class ApproveReservationCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock, TimeProvider clock,
    IReservationPaymentHook paymentHook)
    : IRequestHandler<ApproveReservationCommand, Unit>
{
    public async Task<Unit> Handle(ApproveReservationCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var reservation = await ctx.Reservations
            .Include(x => x.Tutor)
            .Include(x => x.Lesson)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Reservation (ID={request.Id}) was not found.");

        // Ownership (professor item 4): only the tutor of the reservation.
        if (reservation.Tutor.UserId != userId)
            throw new MarketForbiddenException("This reservation does not belong to you.");

        if (reservation.Status != ReservationStatus.Pending)
            throw new MarketBusinessRuleException("reservation.approve.notPending", "Only a pending reservation can be approved.");

        var lesson = reservation.Lesson;

        if (lesson.Status != LessonStatus.Scheduled)
            throw new MarketBusinessRuleException("reservation.approve.lessonNotScheduled", "The lesson of this reservation is no longer scheduled.");

        // Lazy expiry (D17): a Pending request whose lesson has started can no longer be decided.
        if (lesson.StartTime <= localClock.Now)
            throw new MarketBusinessRuleException("reservation.approve.expired", "The lesson has already started, so the request has expired.");

        reservation.Status = ReservationStatus.Approved;
        reservation.ApprovedAtUtc = clock.GetUtcNow().UtcDateTime;

        // The payment record is created by the hook (Payment step), in the same SaveChanges (professor item 11).
        var price = ReservationPricing.Calculate(reservation.Tutor.HourlyRate, lesson.StartTime, lesson.EndTime);
        await paymentHook.OnApprovedAsync(reservation, price, ct);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
