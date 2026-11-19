using Market.Application.Modules.Scheduling.Lessons.Shared;

namespace Market.Application.Modules.Scheduling.Lessons.Queries.ListMy;

public sealed class ListMyLessonsQueryValidator : AbstractValidator<ListMyLessonsQuery>
{
    public ListMyLessonsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status.HasValue)
            .WithMessage("Status is not valid.");

        RuleFor(x => x.Mode)
            .IsInEnum().When(x => x.Mode.HasValue)
            .WithMessage("Mode is not valid.");

        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From!.Value)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("To must not be before From.");

        RuleFor(x => x.SortBy).MustBeLessonSortField();
        RuleFor(x => x.SortDir).MustBeSortDirection();
    }
}
