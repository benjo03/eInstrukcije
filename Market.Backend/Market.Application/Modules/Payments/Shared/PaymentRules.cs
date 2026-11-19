using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.Shared;

/// <summary>Rules and helpers shared by the payment handlers, the hook and the delete handlers.</summary>
internal static class PaymentRules
{
    /// <summary>Stripe refuses charges below 0.50 EUR.</summary>
    public const decimal MinAmount = 0.50m;

    public static long ToMinor(decimal amount)
        => decimal.ToInt64(Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));

    /// <summary>Same payment, same amount and same attempt give the same intent, so a repeated request cannot create a second one.</summary>
    public static string IntentKey(int paymentId, long amountMinor, int attempt) => $"rp-{paymentId}-{amountMinor}-{attempt}";

    public static string RefundKey(int paymentId) => $"rp-{paymentId}-refund";

    /// <summary>An intent in one of these states can still be paid by the browser.</summary>
    public static bool IsPayable(string intentStatus)
        => intentStatus is "requires_payment_method" or "requires_confirmation" or "requires_action";

    public static ReservationPaymentEntity NewPending(int reservationId, ReservationPrice price, string? adminNote = null) => new()
    {
        ReservationId = reservationId,
        Amount = price.Amount,
        SystemFeeAmount = price.SystemFee,
        TutorExpensesAmount = price.TutorAmount,
        Currency = ReservationPaymentEntity.Constraints.Currency,
        Status = ReservationPaymentStatus.Pending,
        AdminNote = adminNote
    };

    /// <summary>
    /// Payments that block deleting a tutor or a student: only payments WITH a Stripe intent that are paid and not fully refunded,
    /// or Pending / Failed (an intent that can still be paid). Payments without an intent (seed data) never count.
    /// Exactly one of the ids is given.
    /// </summary>
    public static Task<int> CountUnsettledAsync(IAppDbContext ctx, int? tutorId, int? studentId, CancellationToken ct)
    {
        return ctx.ReservationPayments
            .Where(p => (tutorId != null && p.Reservation.TutorId == tutorId)
                        || (studentId != null && p.Reservation.StudentId == studentId))
            // A payment without an intent (seed data) never involved real money, so it never counts.
            .Where(p => p.StripePaymentIntentId != null)
            .Where(p => (p.Status == ReservationPaymentStatus.Succeeded && p.RefundedAmount < p.Amount)
                        || p.Status == ReservationPaymentStatus.Pending
                        || p.Status == ReservationPaymentStatus.Failed)
            .CountAsync(ct);
    }
}
