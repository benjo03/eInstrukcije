namespace Market.Application.Modules.Tutoring.Tutors;

/// <summary>
/// Account and profile fields shared by register, own update and admin update.
/// One interface so one validator base (<see cref="TutorFieldsValidator{T}"/>) covers all three commands.
/// </summary>
public interface ITutorFields
{
    string FirstName { get; }
    string LastName { get; }
    string Email { get; }
    string Gender { get; }
    int Age { get; }
    string PhoneNumber { get; }
    int CityId { get; }
    string Qualifications { get; }
    int YearsOfExperience { get; }
    string Availability { get; }
    string Policy { get; }
    decimal HourlyRate { get; }
    bool IsLiveAvailable { get; }
}
