using Market.Application.Modules.Scheduling.Lessons.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListMy;

/// <summary>
/// The logged-in tutor's or student's own lessons (the role comes from the token, there is no id in the request).
/// Replaces the old schedule/{tutorId}, lessons/{studentId} (current week) and tutor/{id} (today) endpoints:
/// a calendar asks for a week with From and To, "today" is From = To = today.
/// An empty result is 200 with an empty page, never 404 (professor item 19).
/// </summary>
public sealed class ListMyLessonsQuery : BasePagedQuery<LessonListItemDto>
{
    /// <summary>"Contains" filter on subject name, tutor name or student name.</summary>
    public string? Search { get; init; }

    public int? SubjectId { get; init; }

    public LessonStatus? Status { get; init; }

    public LessonMode? Mode { get; init; }

    /// <summary>First day (yyyy-MM-dd) of the start-time range, inclusive.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Last day (yyyy-MM-dd) of the start-time range, inclusive.</summary>
    public DateOnly? To { get; init; }

    /// <summary>true = not ended yet, false = already ended (Europe/Sarajevo), null = all.</summary>
    public bool? Upcoming { get; init; }

    /// <summary>StartTime, Subject, Tutor, Student, Status or Mode.</summary>
    public string SortBy { get; init; } = "StartTime";

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "asc";
}
