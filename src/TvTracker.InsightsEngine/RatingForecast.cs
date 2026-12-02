namespace TvTracker.InsightsEngine;

/// <summary>
/// The next season's average episode rating on the provider.
/// </summary>
/// <param name="Low">With <paramref name="High"/>, the 80% range: in backtests, 8 in 10 forecasts like it landed inside.</param>
/// <param name="Backtested">How many past seasons the model was checked against.</param>
public record RatingForecast(int SeasonNumber, double Rating, double Low, double High, int Backtested);
