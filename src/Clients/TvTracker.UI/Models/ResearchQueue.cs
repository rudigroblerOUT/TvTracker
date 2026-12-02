namespace TvTracker.UI.Models;

/// <summary>
/// What to research next (Research.API's queue).
/// </summary>
public record ResearchQueue(IReadOnlyList<QueuedShow> Unresearched, IReadOnlyList<DisagreeingShow> Disagreements, DateTime? CheckedAtUtc,
    IReadOnlyList<RefreshShow>? Refresh = null);
