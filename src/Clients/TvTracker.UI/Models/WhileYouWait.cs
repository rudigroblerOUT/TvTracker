namespace TvTracker.UI.Models;

/// <summary>
/// While you wait: for each show the user is caught up on with a return in view, finished shows that fit before it.
/// </summary>
public record WhileYouWait(int YourMinutesPerWeek, bool PaceAssumed, string? PaceAssumedBecause, IReadOnlyList<Wait> Waits);
