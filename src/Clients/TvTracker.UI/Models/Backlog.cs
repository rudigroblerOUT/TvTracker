namespace TvTracker.UI.Models;

/// <summary>
/// Backlog triage (see Analytics.API's BacklogApi).
/// </summary>
public record Backlog(int Minutes, int YourMinutesPerWeek, int? WeeksToClear, int LetGoMinutes, int CutSavesMinutes,
    IReadOnlyList<BacklogShow> Shows, IReadOnlyList<Comeback> Dropped);
