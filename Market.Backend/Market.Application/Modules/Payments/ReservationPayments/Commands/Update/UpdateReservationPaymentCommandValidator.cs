using Market.Domain.Entities.Payments;

namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Update;

public sealed class UpdateReservationPaymentCommandValidator : AbstractValidator<UpdateReservationPaymentCommand>
{
    public UpdateReservationPaymentCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");

        RuleFor(x => x.AdminNote)
            .MaximumLength(ReservationPaymentEntity.Constraints.AdminNoteMaxLength)
            .WithMessage($"AdminNote must be at most {ReservationPaymentEntity.Constraints.AdminNoteMaxLength} characters.");
    }
}
