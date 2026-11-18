namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetPublicProfile;

/// <summary>Public card. No email, phone, username or age.</summary>
public sealed class GetTutorPublicProfileQueryDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    /// <summary>Relative URL, never a full host URL.</summary>
    public string? ProfileImageUrl { get; init; }

    public string? CityName { get; init; }
    public required string Qualifications { get; init; }
    public required int YearsOfExperience { get; init; }
    public required string Availability { get; init; }
    public required string Policy { get; init; }
    public required decimal HourlyRate { get; init; }
    public required bool IsLiveAvailable { get; init; }
    public required double Rating { get; init; }
    public required List<GetTutorPublicProfileSubjectDto> Subjects { get; init; }
}

public sealed class GetTutorPublicProfileSubjectDto
{
    public required int SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required string DifficultyLevel { get; init; }
    public int? CategoryId { get; init; }
    public string? CategoryName { get; init; }
}
