namespace Market.Application.Modules.Tutoring.Students.Queries.GetMyProfile;

/// <summary>Profile of the logged-in student. No input: the student comes from the token.</summary>
public sealed class GetMyStudentProfileQuery : IRequest<GetMyStudentProfileQueryDto>
{
}
