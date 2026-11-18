namespace Market.Application.Modules.Tutoring.Tutors.Commands.Update;

public sealed class UpdateTutorCommandValidator : TutorFieldsValidator<UpdateTutorCommand>
{
    public UpdateTutorCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
