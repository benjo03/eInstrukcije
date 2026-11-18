namespace Market.Application.Modules.Tutoring.Tutors.Queries.Search;

public sealed class SearchTutorsQueryDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? CityName { get; init; }

    /// <summary>Relative URL, never a full host URL.</summary>
    public string? ProfileImageUrl { get; init; }

    public required string Qualifications { get; init; }
    public required int YearsOfExperience { get; init; }
    public required decimal HourlyRate { get; init; }
    public required bool IsLiveAvailable { get; init; }
    public required double Rating { get; init; }
    public required List<SearchTutorsSubjectDto> Subjects { get; init; }
}

public sealed class SearchTutorsSubjectDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string DifficultyLevel { get; init; }
}
