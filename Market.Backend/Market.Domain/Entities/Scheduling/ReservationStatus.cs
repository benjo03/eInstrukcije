namespace Market.Domain.Entities.Scheduling;

/// <summary>Stored as int (numbers travel in JSON). Paid is set only by the verified Stripe webhook (professor item 6).</summary>
public enum ReservationStatus
{
    Pending = 0,
    Approved = 1,
    Paid = 2,
    Rejected = 3,
    Cancelled = 4
}
