namespace TvTracker.UI.Models;

public record ClockShow(Guid ShowId, string Title, string? PosterUrl, int Minutes, string Period, double PeriodShare, bool Weekend);
