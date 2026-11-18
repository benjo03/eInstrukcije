namespace Market.Application.Modules.Tutoring.Tutors.Queries.GetPublicProfile;

public sealed class GetTutorPublicProfileQueryValidator : AbstractValidator<GetTutorPublicProfileQuery>
{
    public GetTutorPublicProfileQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
