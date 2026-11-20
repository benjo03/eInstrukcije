using System.Text.Json.Serialization;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Shared;

/// <summary>Row of "my reservations" (tutor or student). Lesson times are wall-clock (Europe/Sarajevo), timestamps are UTC.</summary>
public sealed class ReservationListItemDto
{
    public required int Id { get; init; }
    public required int LessonId { get; init; }
    public required ReservationStatus Status { get; init; }

    public required DateTime CreatedAtUtc { get; init; }
    public DateTime? ApprovedAtUtc { get; init; }
    public DateTime? RejectedAtUtc { get; init; }
    public DateTime? CancelledAtUtc { get; init; }

    public required int TutorId { get; init; }
    public required string TutorName { get; init; }

    /// <summary>The tutor's USER id (not the tutor id). The chat API only accepts user ids.</summary>
    public required int TutorUserId { get; init; }

    /// <summary>The tutor's free-text availability (D28), shown next to the requested time.</summary>
    public required string TutorAvailability { get; init; }

    public required int StudentId { get; init; }
    public required string StudentName { get; init; }

    /// <summary>The student's USER id (not the student id). The chat API only accepts user ids.</summary>
    public required int StudentUserId { get; init; }

    public required int SubjectId { get; init; }
    public required string SubjectName { get; init; }

    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }
    public required LessonMode Mode { get; init; }
    public required LessonStatus LessonStatus { get; init; }

    /// <summary>Status of the reservation's payment (Payment step): null while there is no payment row (Pending, Rejected, ...).</summary>
    public Market.Domain.Entities.Payments.ReservationPaymentStatus? PaymentStatus { get; init; }

    /// <summary>Pending and the lesson has already started (Europe/Sarajevo). Computed per request, nothing is stored (lazy expiry).</summary>
    public required bool IsExpired { get; init; }

    /// <summary>Only used to calculate Amount. Not serialized; System.Text.Json rejects a [JsonIgnore] property that is also required.</summary>
    [JsonIgnore]
    public decimal HourlyRate { get; init; }

    /// <summary>Whole minutes between start and end (TotalMinutes, professor item 12).</summary>
    public int DurationMinutes => (int)(EndTime - StartTime).TotalMinutes;

    /// <summary>Price of the lesson, from the one place that calculates it.</summary>
    public decimal Amount => ReservationPricing.Calculate(HourlyRate, StartTime, EndTime).Amount;
}
