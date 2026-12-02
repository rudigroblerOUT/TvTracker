namespace TvTracker.InsightsEngine;

/// <summary>
/// When the next season is likely to start, from the show's own waits between seasons.
/// </summary>
/// <param name="Earliest">With <paramref name="Latest"/>, the 80% range from backtests.</param>
/// <param name="Overdue">Already past <paramref name="Latest"/>: a longer wait than 9 in 10 comparable ones.</param>
public record PremiereForecast(int SeasonNumber, DateOnly Likely, DateOnly Earliest, DateOnly Latest, bool Overdue, int Backtested);
