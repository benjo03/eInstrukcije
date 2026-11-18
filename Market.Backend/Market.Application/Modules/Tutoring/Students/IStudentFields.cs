using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students;

/// <summary>
/// Account and profile fields shared by register, own update and admin update.
/// One interface so one validator base (<see cref="StudentFieldsValidator{T}"/>) covers all three commands.
/// </summary>
public interface IStudentFields
{
    string FirstName { get; }
    string LastName { get; }
    string Email { get; }
    string Gender { get; }
    int Age { get; }
    string PhoneNumber { get; }
    int CityId { get; }
    int Grade { get; }
    EducationLevel EducationLevel { get; }
    PreferredLessonMode PreferredMode { get; }
}
