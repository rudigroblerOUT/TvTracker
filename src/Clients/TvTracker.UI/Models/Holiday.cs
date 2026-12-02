namespace TvTracker.UI.Models;

public record Holiday(string Key, string Name, DateOnly Date, int DaysAway, IReadOnlyList<HolidayEpisode> Episodes,
    IReadOnlyList<HolidayShow> SeasonShows);
