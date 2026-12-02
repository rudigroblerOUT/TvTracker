namespace TvTracker.InsightsEngine;

/// <summary>
/// The gap between the last episode of one season and the first of the next.
/// </summary>
public record SeasonBreak(int AfterSeason, int BeforeSeason, int Days);
