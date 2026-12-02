namespace TvTracker.InsightsEngine;

/// <summary>
/// The episode after which the most viewers stopped: their furthest episode, with nothing watched on the show for
/// <see cref="InsightRules.StoppedAfterDays"/> days (so people mid-binge don't count) and aired episodes still left.
/// </summary>
/// <param name="Share">Stopped viewers as a share (0-1) of all viewers.</param>
public record DropOff(int SeasonNumber, int EpisodeNumber, string Title, int Stopped, double Share);
