using Market.Domain.Common;
using Market.Domain.Entities.Tutoring;

namespace Market.Domain.Entities.Subjects;

/// <summary>
/// Represents a school subject (e.g. Mathematics for high school).
/// </summary>
public class SubjectEntity : BaseEntity
{
    /// <summary>
    /// Name of the subject.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Optional description of the subject.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Free-text difficulty level (e.g. "osnovna skola", "srednja skola").
    /// </summary>
    public string DifficultyLevel { get; set; }

    /// <summary>
    /// Categories (topics) linked to this subject. Read-only: changes are made through <see cref="SubjectCategoryEntity"/>.
    /// </summary>
    public IReadOnlyCollection<SubjectCategoryEntity> SubjectCategories { get; private set; } = new List<SubjectCategoryEntity>();

    /// <summary>
    /// Tutors teaching this subject. Read-only: changes are made through <see cref="TutorSubjectEntity"/>.
    /// </summary>
    public IReadOnlyCollection<TutorSubjectEntity> TutorSubjects { get; private set; } = new List<TutorSubjectEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 300;
        public const int DifficultyLevelMaxLength = 40;
    }
}
