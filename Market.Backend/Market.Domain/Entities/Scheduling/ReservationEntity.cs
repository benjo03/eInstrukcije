using Market.Domain.Common;
using Market.Domain.Entities.Tutoring;

namespace Market.Domain.Entities.Scheduling;

/// <summary>
/// A student's request for one lesson. Created Pending together with the lesson (D9); the tutor approves or rejects it.
/// The request time is <c>CreatedAtUtc</c>. All timestamps are UTC (D17). No logic here.
/// </summary>
public class ReservationEntity : BaseEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = default!;

    /// <summary>Always the tutor of <see cref="Lesson"/> (set from the lesson, never from the client).</summary>
    public int TutorId { get; set; }
    public TutorEntity Tutor { get; set; } = default!;

    public int LessonId { get; set; }
    public LessonEntity Lesson { get; set; } = default!;

    public ReservationStatus Status { get; set; }

    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? RejectedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }

    /// <summary>The payment of this reservation, created Pending on approve (Payment step). Navigation only.</summary>
    public Market.Domain.Entities.Payments.ReservationPaymentEntity? Payment { get; set; }
}
