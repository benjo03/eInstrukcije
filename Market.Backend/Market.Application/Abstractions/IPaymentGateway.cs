namespace Market.Application.Abstractions;

/// <summary>A payment intent as the gateway reports it. Amounts are in minor units (cents).</summary>
public sealed record GatewayIntent(string Id, string Status, long AmountMinor, string Currency, string? ClientSecret);

public sealed record GatewayRefund(string Id, string Status);

public sealed record CreateIntentRequest(
    long AmountMinor, string Currency, int ReservationPaymentId, int ReservationId, string IdempotencyKey);

public enum GatewayEventType
{
    Other,
    PaymentSucceeded,
    PaymentFailed,
    ChargeRefunded
}

/// <summary>A verified webhook event, reduced to what the handlers need (no Stripe types leave Infrastructure).</summary>
public sealed record GatewayEvent(
    string EventId,
    GatewayEventType Type,
    string? PaymentIntentId,
    long AmountMinor,
    string? Currency,
    long RefundedMinor,
    string? FailureMessage);

/// <summary>A call to the payment provider failed (network, rejected request, ...).</summary>
public class PaymentGatewayException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>The webhook signature is missing or does not match.</summary>
public sealed class InvalidWebhookSignatureException(string message, Exception? inner = null)
    : PaymentGatewayException(message, inner);

/// <summary>
/// The only door to the payment provider (Stripe). Implemented in Infrastructure, so Stripe.net is referenced nowhere else.
/// Keys come from configuration (dotnet user-secrets) and are checked when first needed: a missing key throws
/// <see cref="InvalidOperationException"/> with a message that says which key to set.
/// </summary>
public interface IPaymentGateway
{
    string GetPublishableKey();

    Task<GatewayIntent> CreateIntentAsync(CreateIntentRequest request, CancellationToken ct);

    /// <summary>Null when the provider does not know the intent.</summary>
    Task<GatewayIntent?> GetIntentAsync(string intentId, CancellationToken ct);

    Task CancelIntentAsync(string intentId, CancellationToken ct);

    /// <summary>Full refund of the intent. The idempotency key makes a repeated call return the same refund.</summary>
    Task<GatewayRefund> RefundAsync(string intentId, string idempotencyKey, CancellationToken ct);

    /// <summary>Verifies the signature with the webhook secret and parses the event. Throws <see cref="InvalidWebhookSignatureException"/>.</summary>
    GatewayEvent ParseWebhook(string payload, string signatureHeader);
}
