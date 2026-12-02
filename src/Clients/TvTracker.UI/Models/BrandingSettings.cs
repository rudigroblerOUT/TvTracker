namespace TvTracker.UI.Models;

/// <summary>
/// The app's name, accent colour and the company behind it, as an admin set them in Settings; a field left null
/// keeps what the app was configured with.
/// </summary>
/// <param name="CompanyNumber">A phrase, such as "registered in South Africa, no. 2026/123456/07".</param>
public record BrandingSettings(string? AppName = null, string? AccentColor = null, string? Operator = null, string? ContactEmail = null,
    string? OperatorAddress = null, string? CompanyNumber = null, string? GoverningLaw = null)
{
    public static readonly BrandingSettings None = new();
}
