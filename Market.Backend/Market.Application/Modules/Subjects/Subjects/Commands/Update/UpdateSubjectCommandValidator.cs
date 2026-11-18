using Market.Domain.Entities.Subjects;

namespace Market.Application.Modules.Subjects.Subjects.Commands.Update;

public sealed class UpdateSubjectCommandValidator : AbstractValidator<UpdateSubjectCommand>
{
    public UpdateSubjectCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(SubjectEntity.Constraints.NameMaxLength)
            .WithMessage($"Name can be at most {SubjectEntity.Constraints.NameMaxLength} characters long.");

        RuleFor(x => x.Description)
            .MaximumLength(SubjectEntity.Constraints.DescriptionMaxLength)
            .WithMessage($"Description can be at most {SubjectEntity.Constraints.DescriptionMaxLength} characters long.");

        RuleFor(x => x.DifficultyLevel)
            .NotEmpty().WithMessage("Difficulty level is required.")
            .MaximumLength(SubjectEntity.Constraints.DifficultyLevelMaxLength)
            .WithMessage($"Difficulty level can be at most {SubjectEntity.Constraints.DifficultyLevelMaxLength} characters long.");

        RuleFor(x => x.CategoryIds)
            .NotNull().WithMessage("CategoryIds is required (can be empty).")
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("CategoryIds must not contain duplicates.");

        RuleForEach(x => x.CategoryIds)
            .GreaterThan(0).WithMessage("Category id must be a positive value.");
    }
}
