namespace TvTracker.InsightsEngine;

/// <param name="DaysSincePreviousSeason">Days from the previous season's last episode to the premiere.</param>
/// <param name="CatchUpEpisodes">Episodes aired before the premiere: what to watch to be ready.</param>
public record Premiere(
    int SeasonNumber,
    DateTimeOffset PremieresAtUtc,
    int? DaysSincePreviousSeason,
    int CatchUpEpisodes,
    int CatchUpRuntimeMinutes);
