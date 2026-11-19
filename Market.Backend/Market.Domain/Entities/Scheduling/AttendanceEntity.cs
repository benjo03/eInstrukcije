using Market.Domain.Common;
using Market.Domain.Entities.Tutoring;

namespace Market.Domain.Entities.Scheduling;

/// <summary>Entity only (D8). The old project had no endpoint and no screen for it.</summary>
public class AttendanceEntity : BaseEntity
{
    public int LessonId { get; set; }
    public LessonEntity Lesson { get; set; } = default!;

    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = default!;

    public bool IsPresent { get; set; }
}
