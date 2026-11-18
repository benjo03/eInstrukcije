using Market.Domain.Common;
using Market.Domain.Entities.Identity;

namespace Market.Domain.Entities.Tutoring;

/// <summary>
/// Tutor profile. Account data (name, email, city, photo) lives on the 1:1 <see cref="MarketUserEntity"/>.
/// </summary>
public class TutorEntity : BaseEntity
{
    public int UserId { get; set; }
    public MarketUserEntity User { get; set; } = default!;

    public string Qualifications { get; set; } = string.Empty;
    public int YearsOfExperience { get; set; }
    public string Availability { get; set; } = string.Empty;
    public string Policy { get; set; } = string.Empty;

    /// <summary>Price per hour (decimal, never parsed from text).</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>true = the tutor gives lessons in person.</summary>
    public bool IsLiveAvailable { get; set; }

    /// <summary>Average rating. Reviews are entity-only (D8), so nothing recalculates it yet.</summary>
    public double Rating { get; set; }

    /// <summary>Subjects (and optional categories) the tutor teaches. Changes go through <see cref="TutorSubjectEntity"/>.</summary>
    public IReadOnlyCollection<TutorSubjectEntity> TutorSubjects { get; private set; } = new List<TutorSubjectEntity>();

    public static class Constraints
    {
        public const int QualificationsMaxLength = 500;
        public const int AvailabilityMaxLength = 300;
        public const int PolicyMaxLength = 300;
        public const int MaxYearsOfExperience = 60;
        public const decimal MinHourlyRate = 0.01m;
        public const decimal MaxHourlyRate = 1000m;
        public const int MinAge = 14;
        public const int MaxAge = 100;
    }
}
