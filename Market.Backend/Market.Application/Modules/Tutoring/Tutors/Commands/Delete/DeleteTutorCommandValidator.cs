namespace Market.Application.Modules.Tutoring.Tutors.Commands.Delete;

public sealed class DeleteTutorCommandValidator : AbstractValidator<DeleteTutorCommand>
{
    public DeleteTutorCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
