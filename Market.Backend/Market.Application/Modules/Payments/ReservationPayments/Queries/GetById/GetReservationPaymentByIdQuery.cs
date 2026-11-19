using Market.Application.Modules.Payments.ReservationPayments.Queries.List;

namespace Market.Application.Modules.Payments.ReservationPayments.Queries.GetById;

public sealed class GetReservationPaymentByIdQuery : IRequest<ReservationPaymentAdminDto>
{
    [JsonIgnore]
    public int Id { get; set; }
}
