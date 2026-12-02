namespace TvTracker.UI.Models;

/// <param name="Ahead">"you", "them", "level", or null when neither has started.</param>
public record TogetherShow(Guid ShowId, string? Title, string? PosterUrl, PeerProgress You, PeerProgress Them, string? Ahead);
