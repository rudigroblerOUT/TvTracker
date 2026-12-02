namespace TvTracker.UI.Models;

/// <summary>
/// The catch-up planner: what to watch, and at what pace, before a new season (see Analytics.API's CatchUpApi).
/// </summary>
/// <param name="Path">"full" or "cut": which path <paramref name="Weeks"/> follow.</param>
public record CatchUpPlan(Guid ShowId, string Title, string? PosterUrl, CatchUpPremiere Premiere, int DaysLeft, CatchUpPath Full,
    CatchUpPath? Cut, int YourMinutesPerWeek, string Path, IReadOnlyList<CatchUpWeek> Weeks);
