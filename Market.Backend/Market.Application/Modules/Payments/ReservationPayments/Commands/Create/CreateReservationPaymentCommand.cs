namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Create;

/// <summary>
/// Admin creates the payment of an Approved reservation that has none (a backfill; normally approve creates it).
/// There is no amount and no status in the request: the amount is calculated and the payment starts Pending.
/// </summary>
public sealed class CreateReservationPaymentCommand : IRequest<CreateReservationPaymentCommandDto>
{
    public int ReservationId { get; set; }
    public string? AdminNote { get; set; }
}

public sealed class CreateReservationPaymentCommandDto
{
    public required int Id { get; init; }
}
