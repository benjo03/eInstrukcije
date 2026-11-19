using Market.Application.Common.Time;
using Market.Domain.Entities.Scheduling;

namespace Market.Application.Modules.Scheduling.Lessons.Commands.Create;

public sealed class CreateLessonCommandValidator : AbstractValidator<CreateLessonCommand>
{
    public CreateLessonCommandValidator(SarajevoClock clock)
    {
        RuleFor(x => x.TutorId)
            .GreaterThan(0).WithMessage("TutorId must be a positive value.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.Mode)
            .IsInEnum().WithMessage("Mode is not valid.");

        // Wall-clock values only: a "Z" or an offset would silently shift the time.
        RuleFor(x => x.StartTime)
            .Must(v => v.Kind == DateTimeKind.Unspecified)
            .WithMessage("StartTime must be a local time without a time zone (for example 2026-11-25T14:00:00).")
            .Must(v => v.Ticks % TimeSpan.TicksPerMinute == 0 && v.Minute % LessonEntity.Constraints.StepMinutes == 0)
            .WithMessage($"StartTime must be on a {LessonEntity.Constraints.StepMinutes}-minute boundary (for example 14:00 or 14:15).")
            .Must(v => v > clock.Now)
            .WithMessage("A lesson can only be booked in the future.");

        RuleFor(x => x.EndTime)
            .Must(v => v.Kind == DateTimeKind.Unspecified)
            .WithMessage("EndTime must be a local time without a time zone (for example 2026-11-25T15:00:00).")
            .Must(v => v.Ticks % TimeSpan.TicksPerMinute == 0)
            .WithMessage("EndTime must not contain seconds.");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("EndTime must be after StartTime.")
            .Must((x, end) => end.Date == x.StartTime.Date).WithMessage("A lesson must start and end on the same day.")
            .Must((x, end) =>
            {
                var minutes = (end - x.StartTime).TotalMinutes;
                return minutes >= LessonEntity.Constraints.MinDurationMinutes
                       && minutes <= LessonEntity.Constraints.MaxDurationMinutes
                       && minutes % LessonEntity.Constraints.StepMinutes == 0;
            })
            .WithMessage($"A lesson lasts {LessonEntity.Constraints.MinDurationMinutes} to {LessonEntity.Constraints.MaxDurationMinutes} minutes, in steps of {LessonEntity.Constraints.StepMinutes} minutes.");
    }
}
