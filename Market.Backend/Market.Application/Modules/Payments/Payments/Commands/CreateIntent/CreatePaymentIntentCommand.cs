namespace Market.Application.Modules.Payments.Payments.Commands.CreateIntent;

/// <summary>
/// The student pays an Approved reservation. The id comes from the route; the student comes from the token (professor item 18).
/// There is no amount in the request: it is always calculated on the server.
/// </summary>
public sealed class CreatePaymentIntentCommand : IRequest<CreatePaymentIntentCommandDto>
{
    [JsonIgnore]
    public int ReservationId { get; set; }
}

public sealed class CreatePaymentIntentCommandDto
{
    public required int PaymentId { get; init; }

    /// <summary>For the Stripe Payment Element in the browser. Not stored and never logged.</summary>
    public required string ClientSecret { get; init; }

    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
}
