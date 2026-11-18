namespace Market.Application.Modules.Tutoring.Tutors.Commands.Register;

/// <summary>
/// Public tutor registration. There is no role, no id and no photo here:
/// the handler makes the user a tutor itself, and the photo is uploaded after the first login (D26).
/// </summary>
public sealed class RegisterTutorCommand : IRequest<int>, ITutorFields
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
    public required string Qualifications { get; set; }
    public int YearsOfExperience { get; set; }
    public required string Availability { get; set; }
    public required string Policy { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsLiveAvailable { get; set; }
}
