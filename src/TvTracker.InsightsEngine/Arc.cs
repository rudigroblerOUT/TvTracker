namespace TvTracker.InsightsEngine;

/// <param name="DeclineFromSeason">
/// The first season after the peak from which every rated season stayed well below it; null when the show held up.
/// </param>
/// <param name="PeakIsLatest">True when the latest rated season is the best one.</param>
public record Arc(int PeakSeason, double PeakRating, int? DeclineFromSeason, bool PeakIsLatest);
