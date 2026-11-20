using System.Linq.Expressions;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Shared;

/// <summary>Filters, sorting and projection of "my reservations". Everything stays an IQueryable.</summary>
internal static class ReservationListHelper
{
    public const string SortByStatus = "Status";
    public const string SortByLessonStart = "LessonStart";
    public const string SortByCounterpart = "Counterpart";
    public const string SortBySubject = "Subject";
    public const string SortByMode = "Mode";
    public const string SortByRequested = "Requested";

    public static readonly string[] SortFields =
        [SortByStatus, SortByLessonStart, SortByCounterpart, SortBySubject, SortByMode, SortByRequested];

    public static IQueryable<ReservationEntity> ApplyFilters(
        IQueryable<ReservationEntity> q, bool forTutor,
        string? search, ReservationStatus? status, int? subjectId, LessonMode? mode,
        DateOnly? dateFrom, DateOnly? dateTo, bool? upcoming, DateTime nowLocal)
    {
        // Search: the other side's name (student for a tutor, tutor for a student) or the subject name.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = forTutor
                ? q.Where(x => x.Lesson.Subject.Name.Contains(s)
                               || (x.Student.User.Firstname + " " + x.Student.User.Lastname).Contains(s))
                : q.Where(x => x.Lesson.Subject.Name.Contains(s)
                               || (x.Tutor.User.Firstname + " " + x.Tutor.User.Lastname).Contains(s));
        }

        if (status is not null)
        {
            var st = status.Value;
            q = q.Where(x => x.Status == st);
        }

        if (subjectId is not null)
        {
            var id = subjectId.Value;
            q = q.Where(x => x.Lesson.SubjectId == id);
        }

        if (mode is not null)
        {
            var m = mode.Value;
            q = q.Where(x => x.Lesson.Mode == m);
        }

        // The range is by lesson start day: DateFrom = 00:00 of that day, DateTo = end of that day.
        if (dateFrom is not null)
        {
            var start = dateFrom.Value.ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.Lesson.StartTime >= start);
        }

        if (dateTo is not null)
        {
            var endExclusive = dateTo.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.Lesson.StartTime < endExclusive);
        }

        // true = lesson not ended yet, false = already ended (Sarajevo wall-clock "now").
        if (upcoming is not null)
            q = upcoming.Value ? q.Where(x => x.Lesson.EndTime > nowLocal) : q.Where(x => x.Lesson.EndTime <= nowLocal);

        return q;
    }

    public static IQueryable<ReservationListItemDto> SortAndProject(
        IQueryable<ReservationEntity> q, bool forTutor, string sortBy, string sortDir, DateTime nowLocal)
    {
        bool desc = sortDir == "desc";

        IOrderedQueryable<ReservationEntity> ordered = sortBy switch
        {
            SortByLessonStart => Sort(q, x => x.Lesson.StartTime, desc),
            SortByCounterpart => forTutor
                ? Sort(q, x => x.Student.User.Lastname, desc)
                : Sort(q, x => x.Tutor.User.Lastname, desc),
            SortBySubject => Sort(q, x => x.Lesson.Subject.Name, desc),
            SortByMode => Sort(q, x => x.Lesson.Mode, desc),
            SortByRequested => Sort(q, x => x.CreatedAtUtc, desc),
            _ => Sort(q, x => x.Status, desc)
        };

        return ordered
            .ThenBy(x => x.Lesson.StartTime)
            .ThenBy(x => x.Id)
            .Select(x => new ReservationListItemDto
            {
                Id = x.Id,
                LessonId = x.LessonId,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc,
                ApprovedAtUtc = x.ApprovedAtUtc,
                RejectedAtUtc = x.RejectedAtUtc,
                CancelledAtUtc = x.CancelledAtUtc,
                TutorId = x.TutorId,
                TutorName = x.Tutor.User.Firstname + " " + x.Tutor.User.Lastname,
                TutorUserId = x.Tutor.UserId,
                TutorAvailability = x.Tutor.Availability,
                StudentId = x.StudentId,
                StudentUserId = x.Student.UserId,
                StudentName = x.Student.User.Firstname + " " + x.Student.User.Lastname,
                SubjectId = x.Lesson.SubjectId,
                SubjectName = x.Lesson.Subject.Name,
                StartTime = x.Lesson.StartTime,
                EndTime = x.Lesson.EndTime,
                Mode = x.Lesson.Mode,
                LessonStatus = x.Lesson.Status,
                IsExpired = x.Status == ReservationStatus.Pending && x.Lesson.StartTime <= nowLocal,
                PaymentStatus = x.Payment == null ? null : x.Payment.Status,
                HourlyRate = x.Tutor.HourlyRate
            });
    }

    private static IOrderedQueryable<ReservationEntity> Sort<TKey>(
        IQueryable<ReservationEntity> q, Expression<Func<ReservationEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
