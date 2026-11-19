using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Payments.Shared;

/// <summary>Row of "my payments" (student) and "my earnings" (tutor). No admin note and no Stripe ids. Timestamps are UTC, lesson times are wall-clock.</summary>
public sealed class PaymentListItemDto
{
    public required int Id { get; init; }
    public required int ReservationId { get; init; }
    public required ReservationStatus ReservationStatus { get; init; }

    public required int TutorId { get; init; }
    public required string TutorName { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required int SubjectId { get; init; }
    public required string SubjectName { get; init; }

    public required DateTime LessonStart { get; init; }
    public required DateTime LessonEnd { get; init; }

    public required decimal Amount { get; init; }
    public required decimal SystemFeeAmount { get; init; }
    public required decimal TutorExpensesAmount { get; init; }
    public required bool TutorExpensesPaid { get; init; }
    public required string Currency { get; init; }

    public required ReservationPaymentStatus Status { get; init; }
    public DateTime? PaidAtUtc { get; init; }
    public DateTime? RefundRequestedAtUtc { get; init; }
    public DateTime? RefundedAtUtc { get; init; }
    public required decimal RefundedAmount { get; init; }
    public string? FailureReason { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
