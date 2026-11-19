using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Shared;

/// <summary>Row of the admin list and of "my lessons". Times are wall-clock (Europe/Sarajevo), no zone.</summary>
public sealed class LessonListItemDto
{
    public required int Id { get; init; }
    public required int TutorId { get; init; }
    public required string TutorName { get; init; }
    public required int StudentId { get; init; }
    public required string StudentName { get; init; }
    public required int SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }
    public required LessonStatus Status { get; init; }
    public required LessonMode Mode { get; init; }

    /// <summary>The booking request of the lesson. Null only for a lesson from before the Reservation step.</summary>
    public int? ReservationId { get; init; }

    public ReservationStatus? ReservationStatus { get; init; }

    /// <summary>Whole minutes between start and end. Uses TotalMinutes (the old code used .Minutes, professor item 12).</summary>
    public int DurationMinutes => (int)(EndTime - StartTime).TotalMinutes;
}
