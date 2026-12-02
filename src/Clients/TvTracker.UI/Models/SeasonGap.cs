namespace TvTracker.UI.Models;

/// <param name="Scheduled">The next season hasn't started yet; the wait runs to its first date.</param>
public record SeasonGap(int FromSeason, int ToSeason, DateOnly LastEpisode, DateOnly NextEpisode, int Days, bool Scheduled);
