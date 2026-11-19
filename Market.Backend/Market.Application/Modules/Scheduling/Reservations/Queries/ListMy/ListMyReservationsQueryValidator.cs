using Market.Application.Modules.Scheduling.Reservations.Shared;

namespace Market.Application.Modules.Scheduling.Reservations.Queries.ListMy;

public sealed class ListMyReservationsQueryValidator : AbstractValidator<ListMyReservationsQuery>
{
    public ListMyReservationsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status.HasValue)
            .WithMessage("Status is not valid.");

        RuleFor(x => x.SubjectId)
            .GreaterThan(0).When(x => x.SubjectId.HasValue)
            .WithMessage("SubjectId must be a positive value.");

        RuleFor(x => x.Mode)
            .IsInEnum().When(x => x.Mode.HasValue)
            .WithMessage("Mode is not valid.");

        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom!.Value)
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue)
            .WithMessage("DateTo must not be before DateFrom.");

        RuleFor(x => x.SortBy)
            .Must(v => ReservationListHelper.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", ReservationListHelper.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
