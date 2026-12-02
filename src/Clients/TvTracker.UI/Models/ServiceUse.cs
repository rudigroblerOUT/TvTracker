namespace TvTracker.UI.Models;

/// <param name="Verdict">"value", "pricey", "quiet" or "pause".</param>
public record ServiceUse(string Key, string Name, decimal? MonthlyUsd, int Minutes, decimal? CostPerHour, string Verdict,
    IReadOnlyList<ServiceShow> Watched, IReadOnlyList<ServiceShow> Coming);
