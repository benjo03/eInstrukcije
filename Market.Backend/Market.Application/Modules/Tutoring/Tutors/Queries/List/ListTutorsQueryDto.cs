namespace Market.Application.Modules.Tutoring.Tutors.Queries.List;

public sealed class ListTutorsQueryDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Gender { get; init; }
    public int? Age { get; init; }
    public int? CityId { get; init; }
    public string? CityName { get; init; }
    public required string Qualifications { get; init; }
    public required int YearsOfExperience { get; init; }
    public required string Availability { get; init; }
    public required string Policy { get; init; }
    public required decimal HourlyRate { get; init; }
    public required bool IsLiveAvailable { get; init; }
    public required double Rating { get; init; }
    public required int SubjectCount { get; init; }
}
