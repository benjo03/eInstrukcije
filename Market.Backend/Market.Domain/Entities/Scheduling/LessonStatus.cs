namespace Market.Domain.Entities.Scheduling;

/// <summary>Lifecycle of a lesson. The old "Postponed" value was never used and is dropped.</summary>
public enum LessonStatus
{
    Scheduled = 0,
    Held = 1,
    Missed = 2,
    Cancelled = 3
}
