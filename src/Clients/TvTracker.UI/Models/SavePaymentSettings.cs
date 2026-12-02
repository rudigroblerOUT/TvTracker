namespace TvTracker.UI.Models;

/// <param name="Provider">Null leaves it; "" sells nothing.</param>
/// <param name="StripeSecretKey">Null leaves the stored key as it is.</param>
public record SavePaymentSettings(string? Provider, string? StripeSecretKey, string? StripeWebhookSecret, string? StripePortalUrl);
