namespace Market.Application.Modules.Tutoring.Tutors.Commands.UpdateMyProfile;

/// <summary>Updates the profile of the logged-in tutor. The tutor comes from the token, never from the request.</summary>
public sealed class UpdateMyTutorProfileCommand : IRequest<Unit>, ITutorFields
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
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
