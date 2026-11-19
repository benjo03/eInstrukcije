using Market.Domain.Common;
using Market.Domain.Entities.Tutoring;

namespace Market.Domain.Entities.Scheduling;

/// <summary>Entity only (D8). The old project had no endpoint and no screen for it. Review time is <c>CreatedAtUtc</c>.</summary>
public class ReviewEntity : BaseEntity
{
    public int StudentId { get; set; }
    public StudentEntity Student { get; set; } = default!;

    public int TutorId { get; set; }
    public TutorEntity Tutor { get; set; } = default!;

    public int Rating { get; set; }
    public string Text { get; set; } = string.Empty;

    public static class Constraints
    {
        public const int MinRating = 1;
        public const int MaxRating = 5;
        public const int TextMaxLength = 1000;
    }
}
