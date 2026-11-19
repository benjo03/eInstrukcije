using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Shared;

/// <summary>Transitions used by reject (tutor) and by lesson cancel. The caller saves.</summary>
internal static class ReservationRules
{
    /// <summary>Frees the slot: the lesson becomes Cancelled. Only valid for a Scheduled lesson that has not started.</summary>
    public static void CancelLesson(LessonEntity lesson, DateTime nowUtc)
    {
        lesson.Status = LessonStatus.Cancelled;
        lesson.CancelledAtUtc = nowUtc;
    }

    public static void Reject(ReservationEntity reservation, DateTime nowUtc)
    {
        reservation.Status = ReservationStatus.Rejected;
        reservation.RejectedAtUtc = nowUtc;
        CancelLesson(reservation.Lesson, nowUtc);
    }

    public static void Cancel(ReservationEntity reservation, DateTime nowUtc)
    {
        reservation.Status = ReservationStatus.Cancelled;
        reservation.CancelledAtUtc = nowUtc;
    }
}
