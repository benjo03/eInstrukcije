using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.UpdateStatus;

public sealed class UpdateLessonStatusCommandValidator : AbstractValidator<UpdateLessonStatusCommand>
{
    public UpdateLessonStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");

        RuleFor(x => x.Status)
            .Must(v => v == LessonStatus.Held || v == LessonStatus.Missed)
            .WithMessage("Status must be Held or Missed.");
    }
}
