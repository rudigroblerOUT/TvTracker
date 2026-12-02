namespace TvTracker.UI.Models;

/// <param name="Ahead">"you", "them", "level", or null when neither has started.</param>
/// <param name="Gap">How far apart the two are, in episodes.</param>
public record TonightTogetherShow(Guid ShowId, string Title, string? PosterUrl, string? Ahead, int Gap, DateTime? LastWatchedAtUtc,
    IReadOnlyList<TogetherEpisode> Episodes);
