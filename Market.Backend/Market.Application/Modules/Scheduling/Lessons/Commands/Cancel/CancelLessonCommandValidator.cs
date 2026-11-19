namespace Market.Application.Modules.Scheduling.Lessons.Commands.Cancel;

public sealed class CancelLessonCommandValidator : AbstractValidator<CancelLessonCommand>
{
    public CancelLessonCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
