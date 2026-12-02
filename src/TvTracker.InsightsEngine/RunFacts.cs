namespace TvTracker.InsightsEngine;

/// <param name="Seasons">Seasons with at least one aired episode.</param>
public record RunFacts(
    int Seasons,
    int AiredEpisodes,
    int RuntimeMinutes,
    DateTimeOffset? FirstAiredUtc,
    DateTimeOffset? LastAiredUtc,
    SeasonBreak? LongestBreak);
