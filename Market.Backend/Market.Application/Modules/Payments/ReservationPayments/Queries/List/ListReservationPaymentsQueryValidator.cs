using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.ReservationPayments.Queries.List;

public sealed class ListReservationPaymentsQueryValidator
    : PaymentListQueryValidator<ListReservationPaymentsQuery, ReservationPaymentAdminDto>
{
    public ListReservationPaymentsQueryValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).When(x => x.StudentId.HasValue)
            .WithMessage("StudentId must be a positive value.");

        RuleFor(x => x.TutorId)
            .GreaterThan(0).When(x => x.TutorId.HasValue)
            .WithMessage("TutorId must be a positive value.");
    }
}
