using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Shared;

public enum ReservationCancelReason
{
    CancelledByStudent,
    CancelledByTutor,
    CancelledByAdmin
}

/// <summary>
/// Seam between Reservation and Payment (D11, professor item 11). The implementation is
/// <c>Modules/Payments/Shared/ReservationPaymentHook</c>: it creates the payment record on approve (the only place that does)
/// and, on cancel, cancels an unpaid payment or refunds a paid one through Stripe. It changes rows on the context only; the caller
/// saves, so everything is one transaction. On cancel it may call Stripe first and throw (a business rule error) when the refund
/// fails: the caller has not saved yet, so the cancellation does not happen.
/// </summary>
public interface IReservationPaymentHook
{
    Task OnApprovedAsync(ReservationEntity reservation, ReservationPrice price, CancellationToken ct);

    /// <summary>Called after the reservation was set to Cancelled in memory, before the caller saves.</summary>
    Task OnCancelledAsync(ReservationEntity reservation, ReservationCancelReason reason, CancellationToken ct);
}
