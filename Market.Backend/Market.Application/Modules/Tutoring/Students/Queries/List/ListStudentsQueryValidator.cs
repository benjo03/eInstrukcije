using Market.Domain.Entities.Tutoring;

namespace Market.Application.Modules.Tutoring.Students.Queries.List;

public sealed class ListStudentsQueryValidator : AbstractValidator<ListStudentsQuery>
{
    public ListStudentsQueryValidator()
    {
        RuleFor(x => x.CityId)
            .GreaterThan(0).When(x => x.CityId.HasValue)
            .WithMessage("CityId must be a positive value.");

        RuleFor(x => x.EducationLevel)
            .IsInEnum().When(x => x.EducationLevel.HasValue)
            .WithMessage("EducationLevel is not valid.");

        RuleFor(x => x.PreferredMode)
            .IsInEnum().When(x => x.PreferredMode.HasValue)
            .WithMessage("PreferredMode is not valid.");

        // Without a level any grade 1-9 is allowed; with a level the grade must fit it (high school: 1-4).
        RuleFor(x => x.Grade)
            .InclusiveBetween(StudentEntity.Constraints.MinGrade, StudentEntity.Constraints.MaxElementaryGrade)
            .When(x => x.Grade.HasValue)
            .WithMessage($"Grade must be between {StudentEntity.Constraints.MinGrade} and {StudentEntity.Constraints.MaxElementaryGrade}.");

        RuleFor(x => x)
            .Must(x => StudentGradeRules.IsValidGrade(x.Grade!.Value, x.EducationLevel!.Value))
            .When(x => x.Grade.HasValue && x.EducationLevel.HasValue && Enum.IsDefined(x.EducationLevel.Value))
            .WithMessage("Grade does not exist for this education level.");

        RuleFor(x => x.SortBy)
            .Must(v => ListStudentsQuery.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", ListStudentsQuery.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
