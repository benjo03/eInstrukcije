using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Payments.Payments.Queries.GetStatus;

public sealed class GetPaymentStatusQueryDto
{
    public required int PaymentId { get; init; }
    public required int ReservationId { get; init; }
    public required ReservationStatus ReservationStatus { get; init; }
    public required ReservationPaymentStatus PaymentStatus { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public DateTime? PaidAtUtc { get; init; }
    public string? FailureReason { get; init; }
}
