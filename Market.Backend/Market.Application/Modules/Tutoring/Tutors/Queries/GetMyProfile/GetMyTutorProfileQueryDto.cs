namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetMyProfile;

public sealed class GetMyTutorProfileQueryDto
{
    public required int Id { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? Gender { get; init; }
    public int? Age { get; init; }
    public string? PhoneNumber { get; init; }
    public int? CityId { get; init; }
    public string? CityName { get; init; }

    /// <summary>Relative URL (for example /uploads/images/x.png), never a full host URL.</summary>
    public string? ProfileImageUrl { get; init; }

    public required string Qualifications { get; init; }
    public required int YearsOfExperience { get; init; }
    public required string Availability { get; init; }
    public required string Policy { get; init; }
    public required decimal HourlyRate { get; init; }
    public required bool IsLiveAvailable { get; init; }
    public required double Rating { get; init; }
}
