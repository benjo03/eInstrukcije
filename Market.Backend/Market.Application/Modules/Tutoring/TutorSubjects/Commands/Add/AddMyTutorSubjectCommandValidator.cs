namespace Market.Application.Modules.Tutoring.TutorSubjects.Commands.Add;

public sealed class AddMyTutorSubjectCommandValidator : AbstractValidator<AddMyTutorSubjectCommand>
{
    public AddMyTutorSubjectCommandValidator()
    {
        RuleFor(x => x.SubjectId)
            .GreaterThan(0).WithMessage("Subject is required.");

        RuleFor(x => x.CategoryIds)
            .NotNull().WithMessage("CategoryIds is required (can be empty).")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("CategoryIds must not contain duplicates.");

        RuleForEach(x => x.CategoryIds)
            .GreaterThan(0).WithMessage("Category id must be a positive value.");
    }
}
