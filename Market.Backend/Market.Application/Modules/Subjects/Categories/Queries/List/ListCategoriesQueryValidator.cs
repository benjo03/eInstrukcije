namespace Market.Application.Modules.Subjects.Categories.Queries.List;

public sealed class ListCategoriesQueryValidator : AbstractValidator<ListCategoriesQuery>
{
    public ListCategoriesQueryValidator()
    {
        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");
    }
}
