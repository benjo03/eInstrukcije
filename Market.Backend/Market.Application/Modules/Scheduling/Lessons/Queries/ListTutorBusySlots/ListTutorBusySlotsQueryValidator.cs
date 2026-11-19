using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListTutorBusySlots;

public sealed class ListTutorBusySlotsQueryValidator : AbstractValidator<ListTutorBusySlotsQuery>
{
    public ListTutorBusySlotsQueryValidator()
    {
        RuleFor(x => x.TutorId)
            .GreaterThan(0).WithMessage("TutorId must be a positive value.");

        RuleFor(x => x.From)
            .NotEqual(default(DateOnly)).WithMessage("From is required (yyyy-MM-dd).");

        RuleFor(x => x.To)
            .NotEqual(default(DateOnly)).WithMessage("To is required (yyyy-MM-dd).")
            .GreaterThanOrEqualTo(x => x.From).WithMessage("To must not be before From.")
            .Must((x, to) => to.DayNumber - x.From.DayNumber < LessonEntity.Constraints.MaxBusySlotsRangeDays)
            .WithMessage($"The range can be at most {LessonEntity.Constraints.MaxBusySlotsRangeDays} days.");
    }
}
