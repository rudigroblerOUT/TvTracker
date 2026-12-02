namespace TvTracker.InsightsEngine;

/// <param name="Seasons">Finished seasons with enough rated episodes to compare.</param>
/// <param name="BeatSeasonAverage">Of those, how many finales rated above their season's average.</param>
/// <param name="AverageDifference">Finale rating minus season average, averaged over those seasons.</param>
public record FinaleStats(int Seasons, int BeatSeasonAverage, double AverageDifference);
