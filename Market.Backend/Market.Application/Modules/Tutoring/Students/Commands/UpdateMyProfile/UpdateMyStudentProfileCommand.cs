using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Commands.UpdateMyProfile;

/// <summary>Updates the profile of the logged-in student. The student comes from the token, never from the request.</summary>
public sealed class UpdateMyStudentProfileCommand : IRequest<Unit>, IStudentFields
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Gender { get; set; }
    public int Age { get; set; }
    public required string PhoneNumber { get; set; }
    public int CityId { get; set; }
    public int Grade { get; set; }
    public EducationLevel EducationLevel { get; set; }
    public PreferredLessonMode PreferredMode { get; set; }
}
