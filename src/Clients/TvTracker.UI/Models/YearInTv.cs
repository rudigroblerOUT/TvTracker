namespace TvTracker.UI.Models;

/// <summary>
/// A year of the user's viewing (Year in TV).
/// </summary>
public record YearInTv(int Year, IReadOnlyList<int> Years, int Episodes, int Minutes, int Shows, int NewShows, int Bulk,
    int DaysWatched, int LongestStreak, YearDay? BusiestDay, YearMonth? BusiestMonth, IReadOnlyList<YearShow> TopShows,
    IReadOnlyList<YearShare> Genres, YearShare? TopNetwork, IReadOnlyList<YearShow> Finished, IReadOnlyList<YearShow> CaughtUp,
    IReadOnlyList<YearShow> LeftBehind, YearEpisode? BestEpisode, IReadOnlyList<YearShift> Shift, YearCalledIt? CalledIt);
