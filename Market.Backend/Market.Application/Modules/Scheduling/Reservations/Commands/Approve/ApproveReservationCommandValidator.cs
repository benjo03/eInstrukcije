namespace Market.Application.Modules.Scheduling.Reservations.Commands.Approve;

public sealed class ApproveReservationCommandValidator : AbstractValidator<ApproveReservationCommand>
{
    public ApproveReservationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be a positive value.");
    }
}
