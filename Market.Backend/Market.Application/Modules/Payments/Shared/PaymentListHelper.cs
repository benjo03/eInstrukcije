using System.Linq.Expressions;
using Market.Application.Modules.Payments.ReservationPayments.Queries.List;
using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.Shared;

internal enum PaymentViewer
{
    Admin,
    Student,
    Tutor
}

/// <summary>Filters, sorting and projections of the payment lists. Everything stays an IQueryable (database paging).</summary>
internal static class PaymentListHelper
{
    public const string SortByAmount = "Amount";
    public const string SortByStatus = "Status";
    public const string SortByPaidAt = "PaidAt";
    public const string SortByLessonStart = "LessonStart";
    public const string SortByStudent = "Student";
    public const string SortByTutor = "Tutor";
    public const string SortByCreated = "Created";

    public static readonly string[] SortFields =
        [SortByAmount, SortByStatus, SortByPaidAt, SortByLessonStart, SortByStudent, SortByTutor, SortByCreated];

    public static IQueryable<ReservationPaymentEntity> ApplyFilters(
        IQueryable<ReservationPaymentEntity> q, PaymentViewer viewer,
        string? search, ReservationPaymentStatus? status, int? studentId, int? tutorId,
        DateOnly? dateFrom, DateOnly? dateTo, decimal? minAmount, decimal? maxAmount, bool? tutorExpensesPaid)
    {
        // Search: the subject, plus the other side's name (a student searches tutors, a tutor searches students, an admin both).
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = viewer switch
            {
                PaymentViewer.Student => q.Where(x => x.Reservation.Lesson.Subject.Name.Contains(s)
                    || (x.Reservation.Tutor.User.Firstname + " " + x.Reservation.Tutor.User.Lastname).Contains(s)),
                PaymentViewer.Tutor => q.Where(x => x.Reservation.Lesson.Subject.Name.Contains(s)
                    || (x.Reservation.Student.User.Firstname + " " + x.Reservation.Student.User.Lastname).Contains(s)),
                _ => q.Where(x => x.Reservation.Lesson.Subject.Name.Contains(s)
                    || (x.Reservation.Tutor.User.Firstname + " " + x.Reservation.Tutor.User.Lastname).Contains(s)
                    || (x.Reservation.Student.User.Firstname + " " + x.Reservation.Student.User.Lastname).Contains(s))
            };
        }

        if (status is not null)
        {
            var st = status.Value;
            q = q.Where(x => x.Status == st);
        }

        if (studentId is not null)
        {
            var id = studentId.Value;
            q = q.Where(x => x.Reservation.StudentId == id);
        }

        if (tutorId is not null)
        {
            var id = tutorId.Value;
            q = q.Where(x => x.Reservation.TutorId == id);
        }

        // The range is by lesson start day: DateFrom = 00:00 of that day, DateTo = end of that day.
        if (dateFrom is not null)
        {
            var start = dateFrom.Value.ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.Reservation.Lesson.StartTime >= start);
        }

        if (dateTo is not null)
        {
            var endExclusive = dateTo.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            q = q.Where(x => x.Reservation.Lesson.StartTime < endExclusive);
        }

        if (minAmount is not null)
        {
            var min = minAmount.Value;
            q = q.Where(x => x.Amount >= min);
        }

        if (maxAmount is not null)
        {
            var max = maxAmount.Value;
            q = q.Where(x => x.Amount <= max);
        }

        if (tutorExpensesPaid is not null)
        {
            var paid = tutorExpensesPaid.Value;
            q = q.Where(x => x.TutorExpensesPaid == paid);
        }

        return q;
    }

    public static IOrderedQueryable<ReservationPaymentEntity> Sort(
        IQueryable<ReservationPaymentEntity> q, string sortBy, string sortDir)
    {
        bool desc = sortDir == "desc";

        IOrderedQueryable<ReservationPaymentEntity> ordered = sortBy switch
        {
            SortByAmount => OrderBy(q, x => x.Amount, desc),
            SortByStatus => OrderBy(q, x => x.Status, desc),
            SortByPaidAt => OrderBy(q, x => x.PaidAtUtc, desc),
            SortByStudent => OrderBy(q, x => x.Reservation.Student.User.Lastname, desc),
            SortByTutor => OrderBy(q, x => x.Reservation.Tutor.User.Lastname, desc),
            SortByCreated => OrderBy(q, x => x.CreatedAtUtc, desc),
            _ => OrderBy(q, x => x.Reservation.Lesson.StartTime, desc)
        };

        return ordered.ThenBy(x => x.Id);
    }

    public static IQueryable<PaymentListItemDto> ProjectUser(IQueryable<ReservationPaymentEntity> q)
        => q.Select(x => new PaymentListItemDto
        {
            Id = x.Id,
            ReservationId = x.ReservationId,
            ReservationStatus = x.Reservation.Status,
            TutorId = x.Reservation.TutorId,
            TutorName = x.Reservation.Tutor.User.Firstname + " " + x.Reservation.Tutor.User.Lastname,
            StudentId = x.Reservation.StudentId,
            StudentName = x.Reservation.Student.User.Firstname + " " + x.Reservation.Student.User.Lastname,
            SubjectId = x.Reservation.Lesson.SubjectId,
            SubjectName = x.Reservation.Lesson.Subject.Name,
            LessonStart = x.Reservation.Lesson.StartTime,
            LessonEnd = x.Reservation.Lesson.EndTime,
            Amount = x.Amount,
            SystemFeeAmount = x.SystemFeeAmount,
            TutorExpensesAmount = x.TutorExpensesAmount,
            TutorExpensesPaid = x.TutorExpensesPaid,
            Currency = x.Currency,
            Status = x.Status,
            PaidAtUtc = x.PaidAtUtc,
            RefundRequestedAtUtc = x.RefundRequestedAtUtc,
            RefundedAtUtc = x.RefundedAtUtc,
            RefundedAmount = x.RefundedAmount,
            FailureReason = x.FailureReason,
            CreatedAtUtc = x.CreatedAtUtc
        });

    public static IQueryable<ReservationPaymentAdminDto> ProjectAdmin(IQueryable<ReservationPaymentEntity> q)
        => q.Select(x => new ReservationPaymentAdminDto
        {
            Id = x.Id,
            ReservationId = x.ReservationId,
            ReservationStatus = x.Reservation.Status,
            TutorId = x.Reservation.TutorId,
            TutorName = x.Reservation.Tutor.User.Firstname + " " + x.Reservation.Tutor.User.Lastname,
            StudentId = x.Reservation.StudentId,
            StudentName = x.Reservation.Student.User.Firstname + " " + x.Reservation.Student.User.Lastname,
            SubjectId = x.Reservation.Lesson.SubjectId,
            SubjectName = x.Reservation.Lesson.Subject.Name,
            LessonStart = x.Reservation.Lesson.StartTime,
            LessonEnd = x.Reservation.Lesson.EndTime,
            Amount = x.Amount,
            SystemFeeAmount = x.SystemFeeAmount,
            TutorExpensesAmount = x.TutorExpensesAmount,
            TutorExpensesPaid = x.TutorExpensesPaid,
            Currency = x.Currency,
            Status = x.Status,
            StripePaymentIntentId = x.StripePaymentIntentId,
            PaidAtUtc = x.PaidAtUtc,
            RefundRequestedAtUtc = x.RefundRequestedAtUtc,
            RefundedAtUtc = x.RefundedAtUtc,
            RefundedAmount = x.RefundedAmount,
            FailureReason = x.FailureReason,
            AdminNote = x.AdminNote,
            CreatedAtUtc = x.CreatedAtUtc
        });

    private static IOrderedQueryable<ReservationPaymentEntity> OrderBy<TKey>(
        IQueryable<ReservationPaymentEntity> q, Expression<Func<ReservationPaymentEntity, TKey>> key, bool desc)
        => desc ? q.OrderByDescending(key) : q.OrderBy(key);
}
