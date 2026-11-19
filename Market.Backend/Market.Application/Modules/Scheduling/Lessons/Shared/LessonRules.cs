using Market.Application.Common.Time;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Shared;

/// <summary>Rules used by the delete handlers of tutors, students and subjects, and by the tutor-subject removal.</summary>
internal static class LessonRules
{
    /// <summary>Scheduled lessons that have not ended yet (Sarajevo wall-clock).</summary>
    public static IQueryable<LessonEntity> Upcoming(IQueryable<LessonEntity> lessons, SarajevoClock clock)
    {
        var now = clock.Now;
        return lessons.Where(x => x.Status == LessonStatus.Scheduled && x.EndTime > now);
    }

    /// <summary>
    /// Soft-deletes every lesson of a tutor or a student with its attendance rows, so no lesson points to a hidden
    /// tutor or student (soft delete does not cascade). The caller saves.
    /// </summary>
    public static async Task RemoveAllAsync(IAppDbContext ctx, int? tutorId, int? studentId, CancellationToken ct)
    {
        var lessons = await ctx.Lessons
            .Include(x => x.Attendances)
            .Include(x => x.Reservation)
                .ThenInclude(x => x!.Payment)
            .Where(x => (tutorId != null && x.TutorId == tutorId) || (studentId != null && x.StudentId == studentId))
            .ToListAsync(ct);

        foreach (var lesson in lessons)
        {
            foreach (var attendance in lesson.Attendances)
                ctx.Attendances.Remove(attendance);

            // The reservation goes with its lesson, so none points to a hidden person or lesson.
            // The payment row goes with it. The delete handlers already refused unsettled payments (paid and not refunded,
            // or an open intent), so only Pending without an intent, Cancelled and Refunded rows are left here.
            if (lesson.Reservation is not null)
            {
                if (lesson.Reservation.Payment is not null)
                    ctx.ReservationPayments.Remove(lesson.Reservation.Payment);

                ctx.Reservations.Remove(lesson.Reservation);
            }

            ctx.Lessons.Remove(lesson);
        }
    }
}
