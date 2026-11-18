namespace Market.Application.Modules.Subjects.Subjects.Queries.List;

public sealed class ListSubjectsQueryValidator : AbstractValidator<ListSubjectsQuery>
{
    public ListSubjectsQueryValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).When(x => x.CategoryId.HasValue)
            .WithMessage("CategoryId must be a positive value.");

        RuleFor(x => x.MinTutors)
            .GreaterThanOrEqualTo(0).When(x => x.MinTutors.HasValue)
            .WithMessage("MinTutors cannot be negative.");

        RuleFor(x => x.SortBy)
            .Must(v => v == ListSubjectsQuery.SortByName
                    || v == ListSubjectsQuery.SortByDifficultyLevel
                    || v == ListSubjectsQuery.SortByTutorCount)
            .WithMessage($"SortBy must be '{ListSubjectsQuery.SortByName}', '{ListSubjectsQuery.SortByDifficultyLevel}' or '{ListSubjectsQuery.SortByTutorCount}'.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
