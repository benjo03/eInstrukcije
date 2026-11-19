using Market.Domain.Common;
using Market.Domain.Entities.Subjects;
using Market.Domain.Entities.Tutoring;

namespace Market.Domain.Entities.Scheduling;

/// <summary>
/// One lesson between a student and a tutor.
/// <see cref="StartTime"/> and <see cref="EndTime"/> are wall-clock times (Europe/Sarajevo, no zone stored, D17).
/// All other timestamps (CreatedAtUtc, CancelledAtUtc) are UTC.
/// </summary>
public class LessonEntity : BaseEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = default!;

    public int TutorId { get; set; }
    public TutorEntity Tutor { get; set; } = default!;

    public int SubjectId { get; set; }
    public SubjectEntity Subject { get; set; } = default!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public LessonStatus Status { get; set; }
    public LessonMode Mode { get; set; }

    public DateTime? CancelledAtUtc { get; set; }

    /// <summary>The booking request of this lesson (created Pending together with it, D9). Null only for rows from before the Reservation step.</summary>
    public ReservationEntity? Reservation { get; set; }

    /// <summary>Entity only (D8): nothing reads or writes these rows yet.</summary>
    public IReadOnlyCollection<AttendanceEntity> Attendances { get; private set; } = new List<AttendanceEntity>();

    public static class Constraints
    {
        public const int MinDurationMinutes = 30;
        public const int MaxDurationMinutes = 240;

        /// <summary>Start time and duration are multiples of this many minutes.</summary>
        public const int StepMinutes = 15;

        /// <summary>Longest range the busy-slots query accepts, in days.</summary>
        public const int MaxBusySlotsRangeDays = 14;
    }
}
