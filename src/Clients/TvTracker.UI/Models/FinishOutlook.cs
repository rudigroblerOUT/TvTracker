namespace TvTracker.UI.Models;

/// <param name="Status">"on-track", "slowing" or "stalled".</param>
public record FinishOutlook(Guid ShowId, string Title, string? PosterUrl, int Watched, int Aired, int MinutesLeft, string Status,
    DateTime LastWatchedAtUtc, double EpisodesPerWeek, DateOnly? FinishBy, FinishRecord? Record, DropOff? DropOffAhead,
    GetsGoodAhead? GetsGoodAhead = null);
