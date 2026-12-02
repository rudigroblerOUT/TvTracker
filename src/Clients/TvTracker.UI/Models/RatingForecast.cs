namespace TvTracker.UI.Models;

/// <param name="Low">With High, the range 8 in 10 backtested forecasts landed in.</param>
public record RatingForecast(int SeasonNumber, double Rating, double Low, double High, int Backtested);
