using Market.Application.Modules.Payments.Shared;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Create;

public sealed class CreateReservationPaymentCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateReservationPaymentCommand, CreateReservationPaymentCommandDto>
{
    public async Task<CreateReservationPaymentCommandDto> Handle(CreateReservationPaymentCommand request, CancellationToken ct)
    {
        var reservation = await ctx.Reservations
            .Include(x => x.Tutor)
            .Include(x => x.Lesson)
            .Include(x => x.Payment)
            .FirstOrDefaultAsync(x => x.Id == request.ReservationId, ct)
            ?? throw new MarketNotFoundException($"Reservation (ID={request.ReservationId}) was not found.");

        if (reservation.Status != ReservationStatus.Approved)
            throw new MarketBusinessRuleException("reservationPayment.create.notApproved",
                "A payment can only be created for an approved reservation.");

        if (reservation.Payment is not null)
            throw new MarketConflictException("This reservation already has a payment.");

        // Same single price calculation as approve (professor item 11).
        var price = ReservationPricing.Calculate(reservation.Tutor.HourlyRate, reservation.Lesson.StartTime, reservation.Lesson.EndTime);
        if (price.Amount <= 0)
            throw new MarketBusinessRuleException("reservationPayment.create.noAmount", "The lesson price is zero, so there is nothing to pay.");

        var note = string.IsNullOrWhiteSpace(request.AdminNote) ? null : request.AdminNote.Trim();
        var payment = PaymentRules.NewPending(reservation.Id, price, note);

        ctx.ReservationPayments.Add(payment);
        await ctx.SaveChangesAsync(ct);

        return new CreateReservationPaymentCommandDto { Id = payment.Id };
    }
}
