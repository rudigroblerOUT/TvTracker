namespace TvTracker.InsightsEngine;

/// <param name="Rating">The provider's rating: the show's, or the finale's in great endings.</param>
public record NetworkShow(Guid ShowId, string Title, string? PosterUrl, double? Rating);
