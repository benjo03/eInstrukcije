using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Shared;

public enum ReservationCancelReason
{
    CancelledByStudent,
    CancelledByTutor,
    CancelledByAdmin
}

/// <summary>
/// Seam between Reservation and Payment (D11, professor item 11). Implementations only add or change rows on the context;
/// the caller saves, so everything is one transaction. The Payment step replaces <see cref="NoReservationPaymentHook"/>
/// with one that creates the payment record on approve (the only place that does) and cancels it on cancel.
/// </summary>
public interface IReservationPaymentHook
{
    Task OnApprovedAsync(ReservationEntity reservation, ReservationPrice price, CancellationToken ct);

    Task OnCancelledAsync(ReservationEntity reservation, ReservationCancelReason reason, CancellationToken ct);
}

/// <summary>Default until the Payment step: does nothing.</summary>
public sealed class NoReservationPaymentHook : IReservationPaymentHook
{
    public Task OnApprovedAsync(ReservationEntity reservation, ReservationPrice price, CancellationToken ct) => Task.CompletedTask;

    public Task OnCancelledAsync(ReservationEntity reservation, ReservationCancelReason reason, CancellationToken ct) => Task.CompletedTask;
}
