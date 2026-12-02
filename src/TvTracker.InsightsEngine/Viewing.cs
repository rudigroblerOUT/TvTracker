namespace TvTracker.InsightsEngine;

/// <param name="Viewers">Our users who watched at least one episode.</param>
/// <param name="CompletionRate">Share of viewers (0-1) who have watched every aired episode.</param>
/// <param name="Seasons">Viewers per season, for seasons with at least the minimum number.</param>
/// <param name="DropOff">Where the most viewers stopped; null when no episode has the minimum number of them.</param>
public record Viewing(int Viewers, double? CompletionRate, IReadOnlyList<SeasonViewers> Seasons, DropOff? DropOff);
