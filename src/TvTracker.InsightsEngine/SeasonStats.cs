namespace TvTracker.InsightsEngine;

public record SeasonStats(
    int Number,
    int EpisodeCount,
    int AiredCount,
    DateTimeOffset? FirstAirsAtUtc,
    DateTimeOffset? LastAirsAtUtc,
    int RuntimeMinutes,
    RatingPair Rating);
