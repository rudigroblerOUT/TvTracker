namespace TvTracker.InsightsEngine;

/// <param name="SharedTraits">Their signature traits the show has too.</param>
public record FingerprintMatch(Guid ShowId, string Title, string? PosterUrl, double Similarity, IReadOnlyList<string> SharedTraits);
