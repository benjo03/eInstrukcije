namespace Market.Application.Modules.Payments.ReservationPayments.Queries.GetById;

public sealed class GetReservationPaymentByIdQueryValidator : AbstractValidator<GetReservationPaymentByIdQuery>
{
    public GetReservationPaymentByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
