using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.UpdateStatus;

/// <summary>
/// The tutor of the lesson (or an admin) marks a finished lesson as Held or Missed. Id comes from the route.
/// </summary>
public sealed class UpdateLessonStatusCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public LessonStatus Status { get; set; }
}
