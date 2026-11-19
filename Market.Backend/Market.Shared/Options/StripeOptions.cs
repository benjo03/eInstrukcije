namespace Market.Shared.Options;

/// <summary>
/// Typed Stripe settings from the "Stripe" section. The values come from dotnet user-secrets only and are never written to a file
/// in the repository. They are NOT validated on start (that would break dotnet ef and the test environment): each key is checked
/// when it is first needed, and a startup warning lists the missing ones.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    public string? SecretKey { get; init; }
    public string? PublishableKey { get; init; }
    public string? WebhookSecret { get; init; }

    public IReadOnlyList<string> MissingKeys()
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(SecretKey)) missing.Add(nameof(SecretKey));
        if (string.IsNullOrWhiteSpace(PublishableKey)) missing.Add(nameof(PublishableKey));
        if (string.IsNullOrWhiteSpace(WebhookSecret)) missing.Add(nameof(WebhookSecret));
        return missing;
    }
}
