namespace Market.Application.Modules.Subjects.Subjects.Queries.GetById;

public sealed class GetSubjectByIdQueryValidator : AbstractValidator<GetSubjectByIdQuery>
{
    public GetSubjectByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
