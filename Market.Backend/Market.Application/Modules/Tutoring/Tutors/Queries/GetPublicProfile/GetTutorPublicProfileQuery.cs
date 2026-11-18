namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetPublicProfile;

public sealed class GetTutorPublicProfileQuery : IRequest<GetTutorPublicProfileQueryDto>
{
    public int Id { get; init; }
}
