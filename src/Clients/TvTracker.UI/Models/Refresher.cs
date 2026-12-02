namespace TvTracker.UI.Models;

/// <summary>
/// "Previously on…": a rewatch for coming back after a long break (see Analytics.API's RefresherApi).
/// </summary>
public record Refresher(Guid ShowId, string Title, string? PosterUrl, bool Due, DateTime LastWatchedAtUtc, int DaysSince,
    RefresherEpisode LeftOff, RefresherAhead Ahead, RefresherReturn? Returns, int BudgetMinutes, int PlanMinutes,
    IReadOnlyList<RefresherEpisode> Plan);
