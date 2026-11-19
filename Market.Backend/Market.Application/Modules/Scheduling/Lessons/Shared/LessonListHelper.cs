using System.Linq.Expressions;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Shared;

/// <summary>Filters, sorting and projection shared by the admin list and "my lessons". Everything stays an IQueryable.</summary>
internal static class LessonListHelper
{
    public const string SortByStartTime = "StartTime";
    public const string SortBySubject = "Subject";
    public const string SortByTutor = "Tutor";
    public const string SortByStudent = "Student";
    public const string SortByStatus = "Status";
    public const string SortByMode = "Mode";

    public static readonly string[] SortFields =
        [SortByStartTime, SortBySubject, SortByTutor, SortByStudent, SortByStatus, SortByMode];

    public static IQueryable<LessonEntity> ApplyFilters(
        IQueryable<LessonEntity> q,
        string? search, int? subjectId, LessonStatus? status, LessonMode? mode,
        DateOnly? from, DateOnly? to, bool? upcoming, DateTime nowLocal)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x => x.Subject.Name.Contains(s)
                             || (x.Tutor.User.Firstname + " " + x.Tutor.User.Lastname).Contains(s)
                             || (x.Student.User.Firstname + " " + x.Student.User.Lastname).Contains(s));
        }

        if (subjectId is not null)
        {
            var id = subjectId.Value;
            q = q.Where(x => x.SubjectId == id);
        }

        if (status is not null)
        {
            var st = status.Value;
            q = q.Where(x => x.Status == st);
        }

        if (mode is not null)
        {
            var m = mode.Value;
            q = q.Where(x => x.Mode == m);
        }

        // The range is by calendar day: From = 00:00 of that day, To = end of that day.
        if (from is not null)
        {
            var start = from.Value.ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.StartTime >= start);
        }

        if (to is not null)
        {
            var endExclusive = to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.StartTime < endExclusive);
        }

        // true = not ended yet, false = already ended (Sarajevo wall-clock "now").
        if (upcoming is not null)
            q = upcoming.Value ? q.Where(x => x.EndTime > nowLocal) : q.Where(x => x.EndTime <= nowLocal);

        return q;
    }

    public static IQueryable<LessonListItemDto> SortAndProject(IQueryable<LessonEntity> q, string sortBy, string sortDir)
    {
        bool desc = sortDir == "desc";

        IOrderedQueryable<LessonEntity> ordered = sortBy switch
        {
            SortBySubject => Sort(q, x => x.Subject.Name, desc),
            SortByTutor => Sort(q, x => x.Tutor.User.Lastname, desc),
            SortByStudent => Sort(q, x => x.Student.User.Lastname, desc),
            SortByStatus => Sort(q, x => x.Status, desc),
            SortByMode => Sort(q, x => x.Mode, desc),
            _ => Sort(q, x => x.StartTime, desc)
        };

        return ordered
            .ThenBy(x => x.StartTime)
            .ThenBy(x => x.Id)
            .Select(x => new LessonListItemDto
            {
                Id = x.Id,
                TutorId = x.TutorId,
                TutorName = x.Tutor.User.Firstname + " " + x.Tutor.User.Lastname,
                StudentId = x.StudentId,
                StudentName = x.Student.User.Firstname + " " + x.Student.User.Lastname,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject.Name,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                Status = x.Status,
                Mode = x.Mode,
                ReservationId = x.Reservation == null ? (int?)null : x.Reservation.Id,
                ReservationStatus = x.Reservation == null ? (ReservationStatus?)null : x.Reservation.Status
            });
    }

    private static IOrderedQueryable<LessonEntity> Sort<TKey>(
        IQueryable<LessonEntity> q, Expression<Func<LessonEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
