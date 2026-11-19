using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Delete;

public sealed class DeleteReservationPaymentCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteReservationPaymentCommand, Unit>
{
    public async Task<Unit> Handle(DeleteReservationPaymentCommand request, CancellationToken ct)
    {
        var payment = await ctx.ReservationPayments.FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Reservation payment (ID={request.Id}) was not found.");

        // Only a payment where no money moved and no intent exists, or a cancelled one. Paid, refunded and failed rows are
        // kept as the audit trail.
        bool deletable = payment.Status == ReservationPaymentStatus.Cancelled
                         || (payment.Status == ReservationPaymentStatus.Pending && string.IsNullOrEmpty(payment.StripePaymentIntentId));

        if (!deletable)
            throw new MarketBusinessRuleException("reservationPayment.delete.notAllowed",
                "Only a pending payment without a card payment, or a cancelled payment, can be deleted.");

        // Soft delete (SaveChanges turns it into IsDeleted = 1).
        ctx.ReservationPayments.Remove(payment);
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
