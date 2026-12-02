namespace TvTracker.InsightsEngine;

/// <summary>
/// What's likely next for a running show, from models trained and backtested on the catalog's own season history each
/// run. Each part is null when the show doesn't qualify (ended, too little history, or the answer is already known).
/// </summary>
public record Outlook(RatingForecast? NextSeasonRating, RenewalOutlook? Renewal, PremiereForecast? NextSeason);
