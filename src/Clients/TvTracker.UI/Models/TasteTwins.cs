namespace TvTracker.UI.Models;

/// <summary>
/// Taste twins (Analytics.API): anonymous people whose ratings track the user's, and what they loved.
/// </summary>
public record TasteTwins(int RatedShows, int Twins, double? Agreement, string? Reason, IReadOnlyList<TwinShow> AgreeOn, IReadOnlyList<TwinPick> Picks);
