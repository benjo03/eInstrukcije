namespace Market.Application.Modules.Tutoring.Tutors.Queries.Search;

public sealed class SearchTutorsQueryValidator : AbstractValidator<SearchTutorsQuery>
{
    public SearchTutorsQueryValidator()
    {
        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).When(x => x.CategoryId.HasValue)
            .WithMessage("CategoryId must be a positive value.");

        RuleFor(x => x.CityId)
            .GreaterThan(0).When(x => x.CityId.HasValue)
            .WithMessage("CityId must be a positive value.");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue)
            .WithMessage("MinPrice cannot be negative.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0).When(x => x.MaxPrice.HasValue)
            .WithMessage("MaxPrice cannot be negative.");

        RuleFor(x => x)
            .Must(x => x.MinPrice!.Value <= x.MaxPrice!.Value)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("MinPrice cannot be greater than MaxPrice.");

        RuleFor(x => x.SortBy)
            .Must(v => SearchTutorsQuery.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", SearchTutorsQuery.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
