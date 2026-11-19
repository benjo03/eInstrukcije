namespace Market.Application.Modules.Scheduling.Reservations.Commands.Reject;

public sealed class RejectReservationCommandValidator : AbstractValidator<RejectReservationCommand>
{
    public RejectReservationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
