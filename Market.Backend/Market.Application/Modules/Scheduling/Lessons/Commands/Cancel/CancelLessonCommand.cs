namespace Market.Application.Modules.Scheduling.Lessons.Commands.Cancel;

/// <summary>Cancel (replaces the old hard delete). Id comes from the route.</summary>
public sealed class CancelLessonCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
}
