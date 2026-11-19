namespace Market.Domain.Entities.Payments;

/// <summary>
/// Status of a reservation payment. Succeeded, Failed and Refunded are set only by the verified Stripe webhook
/// (professor item 6); Pending is set when the payment row is created and Cancelled when an unpaid reservation is cancelled.
/// Failed is not final: the same intent can be paid later, and the webhook then moves it to Succeeded.
/// </summary>
public enum ReservationPaymentStatus
{
    Pending = 0,
    Succeeded = 1,
    Failed = 2,
    Refunded = 3,
    Cancelled = 4
}
