namespace TvTracker.UI.Models;

/// <param name="Weekday">0 Monday to 6 Sunday.</param>
public record ClockPeak(int Weekday, int Hour, int Minutes);
