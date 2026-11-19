using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.Shared;

/// <summary>Filters, sorting and paging shared by the admin list, "my payments" and "my earnings".</summary>
public abstract class PaymentListQueryBase<TItem> : BasePagedQuery<TItem>
{
    /// <summary>"Contains" filter on the subject name and on the student and tutor names.</summary>
    public string? Search { get; init; }

    public ReservationPaymentStatus? Status { get; init; }

    /// <summary>First lesson start day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Last lesson start day (yyyy-MM-dd), inclusive.</summary>
    public DateOnly? DateTo { get; init; }

    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }

    /// <summary>Amount, Status, PaidAt, LessonStart, Student, Tutor or Created.</summary>
    public string SortBy { get; init; } = PaymentListHelper.SortByLessonStart;

    /// <summary>asc or desc.</summary>
    public string SortDir { get; init; } = "desc";
}

public class PaymentListQueryValidator<TQuery, TItem> : AbstractValidator<TQuery>
    where TQuery : PaymentListQueryBase<TItem>
{
    public PaymentListQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("Search must be at most 100 characters.");

        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status.HasValue)
            .WithMessage("Status is not valid.");

        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom!.Value)
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue)
            .WithMessage("DateTo must not be before DateFrom.");

        RuleFor(x => x.MinAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MinAmount.HasValue)
            .WithMessage("MinAmount must not be negative.");

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(0).When(x => x.MaxAmount.HasValue)
            .WithMessage("MaxAmount must not be negative.");

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(x => x.MinAmount!.Value)
            .When(x => x.MinAmount.HasValue && x.MaxAmount.HasValue)
            .WithMessage("MaxAmount must not be less than MinAmount.");

        RuleFor(x => x.SortBy)
            .Must(v => PaymentListHelper.SortFields.Contains(v))
            .WithMessage($"SortBy must be one of: {string.Join(", ", PaymentListHelper.SortFields)}.");

        RuleFor(x => x.SortDir)
            .Must(v => v == "asc" || v == "desc")
            .WithMessage("SortDir must be 'asc' or 'desc'.");
    }
}
