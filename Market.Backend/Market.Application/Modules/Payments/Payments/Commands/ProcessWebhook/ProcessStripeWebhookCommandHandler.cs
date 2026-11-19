using Market.Application.Modules.Payments.Shared;
using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;
using Microsoft.Extensions.Logging;

namespace Market.Application.Modules.Payments.Payments.Commands.ProcessWebhook;

/// <summary>
/// Handles the verified Stripe events (professor item 6). Idempotent: every event checks the current state, so a repeated or
/// out-of-order event changes nothing. An unknown intent or event type is logged and answered with 200 (no endless retries);
/// a database or Stripe failure throws (500), so Stripe retries.
/// </summary>
public sealed class ProcessStripeWebhookCommandHandler(
    IAppDbContext ctx, IPaymentGateway gateway, TimeProvider clock, ILogger<ProcessStripeWebhookCommandHandler> logger)
    : IRequestHandler<ProcessStripeWebhookCommand, Unit>
{
    public async Task<Unit> Handle(ProcessStripeWebhookCommand request, CancellationToken ct)
    {
        GatewayEvent ev;
        try
        {
            ev = gateway.ParseWebhook(request.Payload, request.Signature);
        }
        catch (InvalidWebhookSignatureException ex)
        {
            logger.LogWarning(ex, "Rejected a Stripe webhook with an invalid signature.");
            throw new ValidationException("The webhook signature is not valid.");
        }

        if (ev.Type == GatewayEventType.Other || string.IsNullOrEmpty(ev.PaymentIntentId))
        {
            logger.LogInformation("Ignored Stripe event {EventId} ({Type}).", ev.EventId, ev.Type);
            return Unit.Value;
        }

        var payment = await ctx.ReservationPayments
            .Include(x => x.Reservation)
                .ThenInclude(x => x.Lesson)
            .FirstOrDefaultAsync(x => x.StripePaymentIntentId == ev.PaymentIntentId, ct);

        if (payment is null)
        {
            logger.LogWarning("Stripe event {EventId} ({Type}) is for an unknown intent; ignored.", ev.EventId, ev.Type);
            return Unit.Value;
        }

        switch (ev.Type)
        {
            case GatewayEventType.PaymentSucceeded:
                await OnSucceededAsync(payment, ev, ct);
                break;
            case GatewayEventType.PaymentFailed:
                await OnFailedAsync(payment, ev, ct);
                break;
            case GatewayEventType.ChargeRefunded:
                await OnRefundedAsync(payment, ev, ct);
                break;
        }

        return Unit.Value;
    }

    private async Task OnSucceededAsync(ReservationPaymentEntity payment, GatewayEvent ev, CancellationToken ct)
    {
        var reservation = payment.Reservation;

        if (payment.Status is ReservationPaymentStatus.Pending or ReservationPaymentStatus.Failed or ReservationPaymentStatus.Cancelled)
        {
            // The charged amount must be the amount we asked for.
            if (ev.AmountMinor != PaymentRules.ToMinor(payment.Amount)
                || !string.Equals(ev.Currency, payment.Currency, StringComparison.OrdinalIgnoreCase))
            {
                logger.LogError(
                    "Stripe event {EventId}: amount {Received} {Currency} does not match payment {PaymentId} ({Expected} {ExpectedCurrency}); not marked paid.",
                    ev.EventId, ev.AmountMinor, ev.Currency, payment.Id, PaymentRules.ToMinor(payment.Amount), payment.Currency);
                return;
            }

            payment.Status = ReservationPaymentStatus.Succeeded;
            payment.PaidAtUtc = clock.GetUtcNow().UtcDateTime;
            payment.FailureReason = null;

            // The webhook is the only place that marks a reservation Paid.
            if (reservation.Status == ReservationStatus.Approved && reservation.Lesson.Status == LessonStatus.Scheduled)
                reservation.Status = ReservationStatus.Paid;

            await ctx.SaveChangesAsync(ct);
        }

        // The money arrived for a reservation that is no longer payable (cancelled while the student was paying):
        // refund it in full. The payment is already saved as Succeeded, so a failed refund throws and Stripe retries the event.
        if (payment.Status == ReservationPaymentStatus.Succeeded
            && reservation.Status != ReservationStatus.Paid
            && payment.RefundRequestedAtUtc is null)
        {
            logger.LogWarning("Payment {PaymentId} succeeded for a reservation that is {Status}; refunding it.", payment.Id, reservation.Status);

            var refund = await gateway.RefundAsync(payment.StripePaymentIntentId!, PaymentRules.RefundKey(payment.Id), ct);
            payment.StripeRefundId = refund.Id;
            payment.RefundRequestedAtUtc = clock.GetUtcNow().UtcDateTime;

            await ctx.SaveChangesAsync(ct);
        }
    }

    private async Task OnFailedAsync(ReservationPaymentEntity payment, GatewayEvent ev, CancellationToken ct)
    {
        // A late failure never downgrades a paid, refunded or cancelled payment.
        if (payment.Status is not (ReservationPaymentStatus.Pending or ReservationPaymentStatus.Failed))
            return;

        var reason = ev.FailureMessage;
        if (reason is { Length: > ReservationPaymentEntity.Constraints.FailureReasonMaxLength })
            reason = reason[..ReservationPaymentEntity.Constraints.FailureReasonMaxLength];

        payment.Status = ReservationPaymentStatus.Failed;
        payment.FailureReason = reason;

        await ctx.SaveChangesAsync(ct);
    }

    private async Task OnRefundedAsync(ReservationPaymentEntity payment, GatewayEvent ev, CancellationToken ct)
    {
        if (payment.Status is not (ReservationPaymentStatus.Succeeded or ReservationPaymentStatus.Refunded))
        {
            logger.LogWarning("Stripe event {EventId}: refund for payment {PaymentId} that is {Status}; ignored.", ev.EventId, payment.Id, payment.Status);
            return;
        }

        // Stripe reports the total refunded so far, so a repeated event sets the same value again.
        var refunded = Math.Min(ev.RefundedMinor / 100m, payment.Amount);
        bool full = refunded >= payment.Amount;

        if (payment.RefundedAmount == refunded && (payment.Status == ReservationPaymentStatus.Refunded) == full)
            return;

        payment.RefundedAmount = refunded;

        if (full)
        {
            payment.Status = ReservationPaymentStatus.Refunded;
            payment.RefundedAtUtc ??= clock.GetUtcNow().UtcDateTime;
        }

        await ctx.SaveChangesAsync(ct);
    }
}
