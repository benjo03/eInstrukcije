using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Commands.Reject;

public sealed class RejectReservationCommandHandler(
    IAppDbContext ctx, IAppCurrentUser currentUser, SarajevoClock localClock, TimeProvider clock)
    : IRequestHandler<RejectReservationCommand, Unit>
{
    public async Task<Unit> Handle(RejectReservationCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketForbiddenException("User is not authenticated.");

        var reservation = await ctx.Reservations
            .Include(x => x.Tutor)
            .Include(x => x.Lesson)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Reservation (ID={request.Id}) was not found.");

        if (reservation.Tutor.UserId != userId)
            throw new MarketForbiddenException("This reservation does not belong to you.");

        if (reservation.Status != ReservationStatus.Pending)
            throw new MarketBusinessRuleException("reservation.reject.notPending", "Only a pending reservation can be rejected.");

        if (reservation.Lesson.Status != LessonStatus.Scheduled)
            throw new MarketBusinessRuleException("reservation.reject.lessonNotScheduled", "The lesson of this reservation is no longer scheduled.");

        if (reservation.Lesson.StartTime <= localClock.Now)
            throw new MarketBusinessRuleException("reservation.reject.expired", "The lesson has already started, so the request has expired.");

        // Rejected reservation and Cancelled lesson in one SaveChanges: the slot is free again.
        ReservationRules.Reject(reservation, clock.GetUtcNow().UtcDateTime);

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
