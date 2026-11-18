using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Queries.GetById;

public sealed class GetStudentByIdQueryDto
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

    /// <summary>Relative URL, never a full host URL.</summary>
    public string? ProfileImageUrl { get; init; }

    public required int Grade { get; init; }
    public required EducationLevel EducationLevel { get; init; }
    public required PreferredLessonMode PreferredMode { get; init; }
}
