namespace Market.Application.Modules.Payments.Payments.Queries.GetStatus;

public sealed class GetPaymentStatusQueryValidator : AbstractValidator<GetPaymentStatusQuery>
{
    public GetPaymentStatusQueryValidator()
    {
        RuleFor(x => x.ReservationId)
            .GreaterThan(0).WithMessage("ReservationId must be a positive value.");
    }
}
