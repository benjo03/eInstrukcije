namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Delete;

public sealed class DeleteReservationPaymentCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
}
