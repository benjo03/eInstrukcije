namespace Market.Application.Modules.Tutoring.Tutors.Commands.Update;

/// <summary>Admin update. Id comes from the route. Username, password and photo are not changed here.</summary>
public sealed class UpdateTutorCommand : IRequest<Unit>, ITutorFields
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
    public required string Qualifications { get; set; }
    public int YearsOfExperience { get; set; }
    public required string Availability { get; set; }
    public required string Policy { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsLiveAvailable { get; set; }
}
