namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Remove;

public sealed class RemoveMyTutorSubjectCommandValidator : AbstractValidator<RemoveMyTutorSubjectCommand>
{
    public RemoveMyTutorSubjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
