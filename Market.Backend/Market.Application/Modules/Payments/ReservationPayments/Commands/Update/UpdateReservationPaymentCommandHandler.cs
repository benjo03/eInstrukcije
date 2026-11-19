using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Update;

public sealed class UpdateReservationPaymentCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateReservationPaymentCommand, Unit>
{
    public async Task<Unit> Handle(UpdateReservationPaymentCommand request, CancellationToken ct)
    {
        var payment = await ctx.ReservationPayments.FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Reservation payment (ID={request.Id}) was not found.");

        // Marking the tutor as paid makes sense only for money that was received and not given back.
        if (request.TutorExpensesPaid && !payment.TutorExpensesPaid && payment.Status != ReservationPaymentStatus.Succeeded)
            throw new MarketBusinessRuleException("reservationPayment.update.notSucceeded",
                "The tutor can only be marked as paid for a succeeded payment.");

        payment.AdminNote = string.IsNullOrWhiteSpace(request.AdminNote) ? null : request.AdminNote.Trim();
        payment.TutorExpensesPaid = request.TutorExpensesPaid;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
