namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Delete;

public sealed class DeleteReservationPaymentCommandValidator : AbstractValidator<DeleteReservationPaymentCommand>
{
    public DeleteReservationPaymentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
