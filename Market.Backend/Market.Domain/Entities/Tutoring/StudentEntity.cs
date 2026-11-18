using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Tutoring;

/// <summary>
/// Student profile. Account data (name, email, city, photo) lives on the 1:1 <see cref="MarketUserEntity"/>.
/// </summary>
public class StudentEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity User { get; set; } = default!;

    /// <summary>School year as a number (the old project stored the word, for example "Drugi").</summary>
    public int Grade { get; set; }

    public EducationLevel EducationLevel { get; set; }

    public PreferredLessonMode PreferredMode { get; set; }

    /// <summary>Entity only (D8): nothing reads or writes these rows yet.</summary>
    public IReadOnlyCollection<StudentSubjectEntity> StudentSubjects { get; private set; } = new List<StudentSubjectEntity>();

    public static class Constraints
    {
        public const int MinGrade = 1;
        public const int MaxElementaryGrade = 9;
        public const int MaxHighSchoolGrade = 4;
        public const int MinAge = 6;
        public const int MaxAge = 100;
    }
}
