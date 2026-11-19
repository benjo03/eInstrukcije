namespace Market.Application.Modules.Payments.ReservationPayments.Commands.Update;

/// <summary>
/// Admin edits the two non-status fields (D24, answer 2). Amount, status, dates and Stripe ids cannot be sent: they do not exist here.
/// </summary>
public sealed class UpdateReservationPaymentCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public string? AdminNote { get; set; }

    /// <summary>The tutor's share has been paid out. Only allowed while the payment is Succeeded.</summary>
    public bool TutorExpensesPaid { get; set; }
}
