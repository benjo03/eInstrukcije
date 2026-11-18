namespace Market.Application.Modules.Tutoring.Students.Commands.Update;

public sealed class UpdateStudentCommandValidator : StudentFieldsValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
