using Market.Application.Modules.Scheduling.Lessons.Shared;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.List;

/// <summary>
/// Admin list of all lessons. Filters, sorting and paging all run in the database.
/// Replaces the old "GET all", which had no parameters at all.
/// </summary>
public sealed class ListLessonsQuery : BasePagedQuery<LessonListItemDto>
{
    /// <summary>"Contains" filter on subject name, tutor name or student name.</summary>
    public string? Search { get; init; }

    public int? TutorId { get; init; }

    public int? StudentId { get; init; }

    public int? SubjectId { get; init; }

    public LessonStatus? Status { get; init; }

    public LessonMode? Mode { get; init; }

    /// <summary>First day (yyyy-MM-dd) of the start-time range, inclusive.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Last day (yyyy-MM-dd) of the start-time range, inclusive.</summary>
    public DateOnly? DateTo { get; init; }

    /// <summary>StartTime, Subject, Tutor, Student, Status or Mode.</summary>
    public string SortBy { get; init; } = "StartTime";

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "desc";
}
