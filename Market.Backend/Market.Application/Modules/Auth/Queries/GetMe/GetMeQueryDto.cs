namespace Market.Application.Modules.Auth.Queries.GetMe;

public sealed class GetMeQueryDto
{
    public required int Id { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public int? Age { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Gender { get; init; }
    public int? CityId { get; init; }
    public string? CityName { get; init; }
    public string? ProfileImageUrl { get; init; }
    public required bool IsAdmin { get; init; }
    public required bool IsTutor { get; init; }
    public required bool IsStudent { get; init; }
}
