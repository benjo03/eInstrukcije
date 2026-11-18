using Market.Domain.Common;
using Market.Domain.Entities.Subjects;

namespace Market.Domain.Entities.Tutoring;

/// <summary>
/// A subject a tutor teaches. Merges the old TutorSubject and TutorSubjectCategory (D5).
/// <see cref="CategoryId"/> null = the whole subject.
/// </summary>
public class TutorSubjectEntity : BaseEntity
{
    public int TutorId { get; set; }
    public TutorEntity Tutor { get; set; } = default!;

    public int SubjectId { get; set; }
    public SubjectEntity Subject { get; set; } = default!;

    public int? CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }
}
