using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.ReservationPayments.Queries.List;

/// <summary>Admin list of all reservation payments: 9 filters (Search, Status, StudentId, TutorId, DateFrom, DateTo, MinAmount, MaxAmount, TutorExpensesPaid), sorting and database paging.</summary>
public sealed class ListReservationPaymentsQuery : PaymentListQueryBase<ReservationPaymentAdminDto>
{
    public int? StudentId { get; init; }
    public int? TutorId { get; init; }

    /// <summary>true = only payments whose tutor share was marked as paid out, false = only the others.</summary>
    public bool? TutorExpensesPaid { get; init; }
}
