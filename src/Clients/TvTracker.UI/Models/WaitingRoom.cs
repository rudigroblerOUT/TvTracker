namespace TvTracker.UI.Models;

/// <summary>
/// Running shows the user is caught up on, soonest back first.
/// </summary>
public record WaitingRoom(IReadOnlyList<WaitingShow> Shows);
