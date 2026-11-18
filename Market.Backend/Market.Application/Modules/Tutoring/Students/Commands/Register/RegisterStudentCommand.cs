using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Commands.Register;

/// <summary>
/// Public student registration. There is no role, no id and no photo here:
/// the handler makes the user a student itself, and the photo is uploaded after the first login (D26).
/// </summary>
public sealed class RegisterStudentCommand : IRequest<int>, IStudentFields
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Gender { get; set; }
    public int Age { get; set; }
    public required string PhoneNumber { get; set; }
    public int CityId { get; set; }
    public int Grade { get; set; }
    public EducationLevel EducationLevel { get; set; }
    public PreferredLessonMode PreferredMode { get; set; }
}
