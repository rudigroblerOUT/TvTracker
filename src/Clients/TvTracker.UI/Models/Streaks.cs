namespace TvTracker.UI.Models;

/// <summary>
/// Streaks: days and weeks in a row of watching, and shows kept up with as they air.
/// </summary>
public record Streaks(int KeptUpDays, int BulkLeftOut, Streak Days, Streak Weeks, IReadOnlyList<KeptUp> KeptUp, IReadOnlyList<StreakDue> Due, KeptUp? Best);
