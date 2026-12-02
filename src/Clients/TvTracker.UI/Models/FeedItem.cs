namespace TvTracker.UI.Models;

/// <param name="Kind">"watched", "finished", "followed" or "rated".</param>
public record FeedItem(Guid Id, string UserId, string DisplayName, string Kind, Guid ShowId, string? ShowTitle, string? PosterUrl,
    int Episodes, EpisodeCode? First, EpisodeCode? Last, int? Stars, DateTime OccurredAtUtc, string? Avatar = null);
