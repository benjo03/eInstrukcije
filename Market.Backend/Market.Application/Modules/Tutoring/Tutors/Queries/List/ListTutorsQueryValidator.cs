namespace Market.Application.Modules.Tutoring.Tutors.Queries.List;

public sealed class ListTutorsQueryValidator : AbstractValidator<ListTutorsQuery>
{
    public ListTutorsQueryValidator()
    {
        RuleFor(x => x.CityId)
            .GreaterThan(0).When(x => x.CityId.HasValue)
            .WithMessage("CityId must be a positive value.");

        RuleFor(x => x.MinHourlyRate)
            .GreaterThanOrEqualTo(0).When(x => x.MinHourlyRate.HasValue)
            .WithMessage("MinHourlyRate cannot be negative.");

        RuleFor(x => x.MaxHourlyRate)
            .GreaterThanOrEqualTo(0).When(x => x.MaxHourlyRate.HasValue)
            .WithMessage("MaxHourlyRate cannot be negative.");

        RuleFor(x => x)
            .Must(x => x.MinHourlyRate!.Value <= x.MaxHourlyRate!.Value)
            .When(x => x.MinHourlyRate.HasValue && x.MaxHourlyRate.HasValue)
            .WithMessage("MinHourlyRate cannot be greater than MaxHourlyRate.");

        RuleFor(x => x.SortBy)
            .Must(v => ListTutorsQuery.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", ListTutorsQuery.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
