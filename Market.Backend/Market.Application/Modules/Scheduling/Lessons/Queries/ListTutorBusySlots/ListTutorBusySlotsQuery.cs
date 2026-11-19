namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListTutorBusySlots;

/// <summary>
/// Times a tutor is already booked, for the booking calendar. Times only, no names (the old schedule/{tutorId}
/// endpoint exposed every student name to anyone). The range is required and at most 14 days.
/// </summary>
public sealed class ListTutorBusySlotsQuery : BasePagedQuery<ListTutorBusySlotsQueryDto>
{
    public int TutorId { get; init; }

    /// <summary>First day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly From { get; init; }

    /// <summary>Last day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly To { get; init; }
}
