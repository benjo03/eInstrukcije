using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Commands.Update;

/// <summary>Admin update. Id comes from the route. Username, password and photo are not changed here.</summary>
public sealed class UpdateStudentCommand : IRequest<Unit>, IStudentFields
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Gender { get; set; }
    public int Age { get; set; }
    public required string PhoneNumber { get; set; }
    public int CityId { get; set; }
    public int Grade { get; set; }
    public EducationLevel EducationLevel { get; set; }
    public PreferredLessonMode PreferredMode { get; set; }
}
