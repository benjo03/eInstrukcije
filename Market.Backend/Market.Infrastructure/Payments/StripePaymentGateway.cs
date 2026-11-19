using Market.Application.Abstractions;
using Market.Shared.Options;
using Microsoft.Extensions.Options;
using Stripe;

namespace Market.Infrastructure.Payments;

/// <summary>
/// The only class that uses Stripe.net. Uses its own <see cref="StripeClient"/> (no global api key). Each key is read and checked
/// when the call that needs it is made.
/// </summary>
public sealed class StripePaymentGateway(IOptions<StripeOptions> options) : IPaymentGateway
{
    private StripeClient? _client;
    private string? _clientKey;

    public string GetPublishableKey() => Require(options.Value.PublishableKey, nameof(StripeOptions.PublishableKey));

    public async Task<GatewayIntent> CreateIntentAsync(CreateIntentRequest request, CancellationToken ct)
    {
        var service = new PaymentIntentService(Client());

        var create = new PaymentIntentCreateOptions
        {
            Amount = request.AmountMinor,
            Currency = request.Currency.ToLowerInvariant(),
            // Card only: no redirect payment methods, so the browser never leaves the page.
            AllowedPaymentMethodTypes = ["card"],
            Metadata = new Dictionary<string, string>
            {
                ["ReservationPaymentId"] = request.ReservationPaymentId.ToString(),
                ["ReservationId"] = request.ReservationId.ToString()
            }
        };

        try
        {
            var intent = await service.CreateAsync(create, new RequestOptions { IdempotencyKey = request.IdempotencyKey }, ct);
            return Map(intent);
        }
        catch (StripeException ex)
        {
            throw Wrap(ex);
        }
    }

    public async Task<GatewayIntent?> GetIntentAsync(string intentId, CancellationToken ct)
    {
        var service = new PaymentIntentService(Client());

        try
        {
            return Map(await service.GetAsync(intentId, cancellationToken: ct));
        }
        catch (StripeException ex) when (ex.StripeError?.Code == "resource_missing")
        {
            return null;
        }
        catch (StripeException ex)
        {
            throw Wrap(ex);
        }
    }

    public async Task CancelIntentAsync(string intentId, CancellationToken ct)
    {
        var service = new PaymentIntentService(Client());

        try
        {
            await service.CancelAsync(intentId, cancellationToken: ct);
        }
        catch (StripeException ex)
        {
            throw Wrap(ex);
        }
    }

    public async Task<GatewayRefund> RefundAsync(string intentId, string idempotencyKey, CancellationToken ct)
    {
        var service = new RefundService(Client());

        try
        {
            var refund = await service.CreateAsync(
                new RefundCreateOptions { PaymentIntent = intentId },
                new RequestOptions { IdempotencyKey = idempotencyKey },
                ct);

            return new GatewayRefund(refund.Id, refund.Status);
        }
        catch (StripeException ex)
        {
            throw Wrap(ex);
        }
    }

    public GatewayEvent ParseWebhook(string payload, string signatureHeader)
    {
        var secret = Require(options.Value.WebhookSecret, nameof(StripeOptions.WebhookSecret));

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(payload, signatureHeader, secret, throwOnApiVersionMismatch: false);
        }
        catch (StripeException ex)
        {
            throw new InvalidWebhookSignatureException("The Stripe webhook signature is not valid.", ex);
        }

        switch (stripeEvent.Type)
        {
            case "payment_intent.succeeded" when stripeEvent.Data.Object is PaymentIntent succeeded:
                return new GatewayEvent(stripeEvent.Id, GatewayEventType.PaymentSucceeded, succeeded.Id,
                    succeeded.AmountReceived, succeeded.Currency, 0, null);

            case "payment_intent.payment_failed" when stripeEvent.Data.Object is PaymentIntent failed:
                return new GatewayEvent(stripeEvent.Id, GatewayEventType.PaymentFailed, failed.Id,
                    failed.Amount, failed.Currency, 0, failed.LastPaymentError?.Message);

            case "charge.refunded" when stripeEvent.Data.Object is Charge charge:
                return new GatewayEvent(stripeEvent.Id, GatewayEventType.ChargeRefunded, charge.PaymentIntentId,
                    charge.Amount, charge.Currency, charge.AmountRefunded, null);

            default:
                return new GatewayEvent(stripeEvent.Id, GatewayEventType.Other, null, 0, null, 0, null);
        }
    }

    private StripeClient Client()
    {
        var key = Require(options.Value.SecretKey, nameof(StripeOptions.SecretKey));

        if (_client is null || _clientKey != key)
        {
            _client = new StripeClient(key);
            _clientKey = key;
        }

        return _client;
    }

    private static string Require(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                $"Stripe is not configured: {StripeOptions.SectionName}:{name} is missing. " +
                $"Set it with: dotnet user-secrets set \"{StripeOptions.SectionName}:{name}\" \"<value>\" --project Market.API");

        return value;
    }

    private static GatewayIntent Map(PaymentIntent intent)
        => new(intent.Id, intent.Status, intent.Amount, intent.Currency, intent.ClientSecret);

    private static PaymentGatewayException Wrap(StripeException ex)
    {
        // Stripe's authentication error echoes (a masked part of) the secret key in its message. Never pass that text on:
        // the message and the inner exception end up in the log and, in Development, in the error details.
        if (ex.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
            return new PaymentGatewayException(
                $"Stripe rejected the secret key. Check {StripeOptions.SectionName}:{nameof(StripeOptions.SecretKey)}.");

        return new PaymentGatewayException(ex.StripeError?.Message ?? ex.Message, ex);
    }
}
