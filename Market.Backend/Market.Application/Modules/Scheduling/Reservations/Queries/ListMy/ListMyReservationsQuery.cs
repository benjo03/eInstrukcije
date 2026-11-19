using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Reservations.Queries.ListMy;

/// <summary>
/// The logged-in tutor's or student's own reservations (the role comes from the token, there is no id in the request).
/// Replaces the old GET tutor/{tutorId}. An empty result is 200 with an empty page.
/// </summary>
public sealed class ListMyReservationsQuery : BasePagedQuery<ReservationListItemDto>
{
    /// <summary>"Contains" filter on the other side's name (student for a tutor, tutor for a student) or the subject name.</summary>
    public string? Search { get; init; }

    public ReservationStatus? Status { get; init; }

    public int? SubjectId { get; init; }

    public LessonMode? Mode { get; init; }

    /// <summary>First lesson start day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Last lesson start day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly? DateTo { get; init; }

    /// <summary>true = lesson not ended yet, false = already ended (Europe/Sarajevo), null = all.</summary>
    public bool? Upcoming { get; init; }

    /// <summary>Status, LessonStart, Counterpart, Subject, Mode or Requested.</summary>
    public string SortBy { get; init; } = "Status";

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";
}
