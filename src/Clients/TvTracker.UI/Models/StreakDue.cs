namespace TvTracker.UI.Models;

/// <param name="WatchBy">The last day watching it keeps the run.</param>
public record StreakDue(Guid ShowId, string Title, string? PosterUrl, int Season, int Episode, DateOnly WatchBy, int Streak);
