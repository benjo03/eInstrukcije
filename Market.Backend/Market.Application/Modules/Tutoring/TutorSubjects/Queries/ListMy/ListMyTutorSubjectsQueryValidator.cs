namespace Market.Application.Modules.Tutoring.TutorSubjects.Queries.ListMy;

public sealed class ListMyTutorSubjectsQueryValidator : AbstractValidator<ListMyTutorSubjectsQuery>
{
    public ListMyTutorSubjectsQueryValidator()
    {
        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).When(x => x.CategoryId.HasValue)
            .WithMessage("CategoryId must be a positive value.");

        RuleFor(x => x.SortBy)
            .Must(v => ListMyTutorSubjectsQuery.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", ListMyTutorSubjectsQuery.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
