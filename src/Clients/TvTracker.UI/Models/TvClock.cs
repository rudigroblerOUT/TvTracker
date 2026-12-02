namespace TvTracker.UI.Models;

/// <summary>
/// Your TV clock: when the user watches, from their last year of watches (bulk marks left out).
/// </summary>
/// <param name="Grid">Minutes by weekday (Monday first) and hour.</param>
public record TvClock(bool Enough, DateOnly Since, int Episodes, int Minutes, int BulkLeftOut, IReadOnlyList<IReadOnlyList<int>> Grid,
    IReadOnlyList<ClockLabel> Labels, ClockPeak? Peak, IReadOnlyList<ClockShare> Periods, double WeekendShare, Sittings? Sittings,
    IReadOnlyList<ClockShow> Shows);
