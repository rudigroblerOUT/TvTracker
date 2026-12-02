namespace TvTracker.UI.Models;

/// <summary>
/// How payments are set up (Identity.API's PaymentSettingsApi). Keys are never sent: each says where the one in force
/// comes from ("settings", "configuration", or "" when not set).
/// </summary>
/// <param name="Provider">The provider in force; "" when nothing is sold.</param>
/// <param name="Missing">What the provider still needs before plans can be bought.</param>
/// <param name="WebhookUrls">Where each provider sends its events, by provider name, when the site's public address is known; else empty.</param>
/// <param name="HasStored">Something was set on the page, so there is something to go back to configuration from.</param>
public record PaymentSettings(string Provider, string ProviderFrom, IReadOnlyList<string> Providers, string StripeSecretKey,
    string StripeWebhookSecret, string? StripePortalUrl, string StripePortalUrlFrom, string? ReturnUrl, IReadOnlyList<string> Missing,
    IReadOnlyDictionary<string, string> WebhookUrls, bool CanStoreSecrets, bool HasStored, DateTime? UpdatedAtUtc, string? UpdatedBy,
    bool KeysUnreadable = false);
