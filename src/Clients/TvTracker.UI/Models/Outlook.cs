namespace TvTracker.UI.Models;

/// <summary>
/// Forecasts for a running show; each part is null when the show doesn't qualify.
/// </summary>
public record Outlook(RatingForecast? NextSeasonRating, RenewalOutlook? Renewal, PremiereForecast? NextSeason);
