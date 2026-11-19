using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.List;

public sealed class ListLessonsQueryValidator : AbstractValidator<ListLessonsQuery>
{
    public ListLessonsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

        RuleFor(x => x.TutorId)
            .GreaterThan(0).When(x => x.TutorId.HasValue)
            .WithMessage("TutorId must be a positive value.");

        RuleFor(x => x.StudentId)
            .GreaterThan(0).When(x => x.StudentId.HasValue)
            .WithMessage("StudentId must be a positive value.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status.HasValue)
            .WithMessage("Status is not valid.");

        RuleFor(x => x.Mode)
            .IsInEnum().When(x => x.Mode.HasValue)
            .WithMessage("Mode is not valid.");

        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom!.Value)
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue)
            .WithMessage("DateTo must not be before DateFrom.");

        RuleFor(x => x.SortBy).MustBeLessonSortField();
        RuleFor(x => x.SortDir).MustBeSortDirection();
    }
}
