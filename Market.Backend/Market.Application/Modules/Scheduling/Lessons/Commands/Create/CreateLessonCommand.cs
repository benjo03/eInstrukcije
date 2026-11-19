using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.Create;

/// <summary>
/// A student books a lesson. The student is the logged-in user (no student id in the request, professor item 4).
/// StartTime and EndTime are wall-clock times in Europe/Sarajevo without a zone, for example "2026-11-25T14:00:00".
/// </summary>
public sealed class CreateLessonCommand : IRequest<int>
{
    public int TutorId { get; set; }
    public int SubjectId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public LessonMode Mode { get; set; }
}
