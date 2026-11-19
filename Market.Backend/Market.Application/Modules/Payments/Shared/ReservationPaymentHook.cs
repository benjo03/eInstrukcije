using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.Payments.Shared;

/// <summary>
/// The real <see cref="IReservationPaymentHook"/> (D11). It is the ONE place that creates a payment row (on approve, professor
/// item 11) and the place that refunds a paid reservation that is cancelled. Callers save, so the row is part of their transaction.
/// If a Stripe call fails, the exception propagates before the caller saves, so nothing is changed.
/// </summary>
public sealed class ReservationPaymentHook(
    IAppDbContext ctx, IPaymentGateway gateway, TimeProvider clock, ILogger<ReservationPaymentHook> logger)
    : IReservationPaymentHook
{
    public async Task OnApprovedAsync(ReservationEntity reservation, ReservationPrice price, CancellationToken ct)
    {
        // Defensive: the unique index allows one live payment per reservation.
        if (await ctx.ReservationPayments.AnyAsync(x => x.ReservationId == reservation.Id, ct))
            return;

        ctx.ReservationPayments.Add(PaymentRules.NewPending(reservation.Id, price));
    }

    public async Task OnCancelledAsync(ReservationEntity reservation, ReservationCancelReason reason, CancellationToken ct)
    {
        // The reservation is already Cancelled in memory here, so the payment status (not the reservation status) tells
        // whether money was paid.
        var payment = await ctx.ReservationPayments.FirstOrDefaultAsync(x => x.ReservationId == reservation.Id, ct);
        if (payment is null)
            return;

        switch (payment.Status)
        {
            case ReservationPaymentStatus.Succeeded:
                await RefundAsync(payment, reason, ct);
                break;

            case ReservationPaymentStatus.Pending or ReservationPaymentStatus.Failed:
                await CancelUnpaidAsync(payment, ct);
                break;
        }
    }

    /// <summary>
    /// Full refund, always (answer 10). The payment stays Succeeded with RefundRequestedAtUtc until the verified
    /// charge.refunded webhook sets Refunded (professor item 6).
    /// </summary>
    private async Task RefundAsync(ReservationPaymentEntity payment, ReservationCancelReason reason, CancellationToken ct)
    {
        if (payment.RefundRequestedAtUtc is not null)
            return;

        if (payment.TutorExpensesPaid)
            throw new MarketBusinessRuleException("payment.refund.tutorPaid",
                "The tutor has already been paid for this lesson, so it cannot be refunded here. Contact an administrator.");

        if (string.IsNullOrEmpty(payment.StripePaymentIntentId))
            throw new MarketBusinessRuleException("payment.refund.noIntent",
                "This payment has no card payment behind it, so it cannot be refunded automatically.");

        try
        {
            var refund = await gateway.RefundAsync(payment.StripePaymentIntentId, PaymentRules.RefundKey(payment.Id), ct);
            payment.StripeRefundId = refund.Id;
            payment.RefundRequestedAtUtc = clock.GetUtcNow().UtcDateTime;
        }
        catch (PaymentGatewayException ex)
        {
            logger.LogError(ex, "Refund of payment {PaymentId} failed ({Reason}).", payment.Id, reason);
            throw new MarketBusinessRuleException("payment.refund.failed",
                "The refund could not be made, so the lesson was not cancelled. Please try again.", ex);
        }
    }

    /// <summary>
    /// Nothing was paid: the payment becomes Cancelled and an open intent is cancelled at Stripe, best effort. If the card was
    /// charged in the meantime, the webhook records it and refunds it (the reservation is no longer Approved).
    /// </summary>
    private async Task CancelUnpaidAsync(ReservationPaymentEntity payment, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(payment.StripePaymentIntentId))
        {
            try
            {
                await gateway.CancelIntentAsync(payment.StripePaymentIntentId, ct);
            }
            catch (PaymentGatewayException ex)
            {
                logger.LogWarning(ex, "Could not cancel the intent of payment {PaymentId}; the webhook compensates if it was paid.", payment.Id);
            }
        }

        payment.Status = ReservationPaymentStatus.Cancelled;
    }
}
