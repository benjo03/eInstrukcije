namespace Market.Application.Modules.Payments.Payments.Queries.GetStatus;

/// <summary>The student's own payment of one reservation: what the pay dialog polls until the webhook has finished.</summary>
public sealed class GetPaymentStatusQuery : IRequest<GetPaymentStatusQueryDto>
{
    [JsonIgnore]
    public int ReservationId { get; set; }
}
