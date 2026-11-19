namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListTutorBusySlots;

/// <summary>One booked time range (wall-clock, Europe/Sarajevo). No lesson id, no names.</summary>
public sealed class ListTutorBusySlotsQueryDto
{
    public required DateTime StartTime { get; init; }
    public required DateTime EndTime { get; init; }
}
