using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Create;

public sealed class CreateReservationPaymentCommandValidator : AbstractValidator<CreateReservationPaymentCommand>
{
    public CreateReservationPaymentCommandValidator()
    {
        RuleFor(x => x.ReservationId)
            .GreaterThan(0).WithMessage("ReservationId must be a positive value.");

        RuleFor(x => x.AdminNote)
            .MaximumLength(ReservationPaymentEntity.Constraints.AdminNoteMaxLength)
            .WithMessage($"AdminNote must be at most {ReservationPaymentEntity.Constraints.AdminNoteMaxLength} characters.");
    }
}
