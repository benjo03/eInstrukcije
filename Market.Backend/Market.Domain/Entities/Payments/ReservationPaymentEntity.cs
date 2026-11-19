using Market.Domain.Common;
using Market.Domain.Entities.Scheduling;

namespace Market.Domain.Entities.Payments;

/// <summary>
/// The payment of one reservation (at most one live row per reservation). Created Pending when the tutor approves the
/// reservation. All timestamps are UTC (D17). No logic here.
/// </summary>
public class ReservationPaymentEntity : BaseEntity
{
    public int ReservationId { get; set; }
    public ReservationEntity Reservation { get; set; } = default!;

    /// <summary>What the student pays (from the one price calculation, never from the client).</summary>
    public decimal Amount { get; set; }

    /// <summary>The system's share of <see cref="Amount"/>.</summary>
    public decimal SystemFeeAmount { get; set; }

    /// <summary>What the tutor earns (typo of the old project fixed: Expenses).</summary>
    public decimal TutorExpensesAmount { get; set; }

    /// <summary>Admin flag: the tutor has been paid out. Only allowed for a Succeeded payment.</summary>
    public bool TutorExpensesPaid { get; set; }

    public string Currency { get; set; } = Constraints.Currency;

    public ReservationPaymentStatus Status { get; set; }

    public string? StripePaymentIntentId { get; set; }

    /// <summary>Incremented when an intent is replaced; part of the Stripe idempotency key.</summary>
    public int IntentAttempt { get; set; }

    public string? StripeRefundId { get; set; }

    public decimal RefundedAmount { get; set; }

    public DateTime? PaidAtUtc { get; set; }
    public DateTime? RefundRequestedAtUtc { get; set; }
    public DateTime? RefundedAtUtc { get; set; }

    public string? FailureReason { get; set; }
    public string? AdminNote { get; set; }

    public static class Constraints
    {
        public const string Currency = "EUR";
        public const int CurrencyLength = 3;
        public const int StripeIdMaxLength = 255;
        public const int FailureReasonMaxLength = 500;
        public const int AdminNoteMaxLength = 500;
    }
}
