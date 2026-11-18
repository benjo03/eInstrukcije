using Market.Domain.Common;
using Market.Domain.Entities.Subjects;

namespace Market.Domain.Entities.Tutoring;

/// <summary>
/// A subject a student is interested in. Entity and EF configuration only (D8):
/// no commands, queries, controller or UI.
/// </summary>
public class StudentSubjectEntity : BaseEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = default!;

    public int SubjectId { get; set; }
    public SubjectEntity Subject { get; set; } = default!;
}
