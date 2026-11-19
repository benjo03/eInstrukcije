namespace Market.Application.Modules.Payments.Payments.Commands.ProcessWebhook;

/// <summary>The raw Stripe webhook request: the exact body and the Stripe-Signature header. The only code path that changes a payment status.</summary>
public sealed class ProcessStripeWebhookCommand : IRequest<Unit>
{
    public required string Payload { get; init; }
    public required string Signature { get; init; }
}
