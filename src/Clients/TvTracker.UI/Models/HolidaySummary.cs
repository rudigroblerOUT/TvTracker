namespace TvTracker.UI.Models;

/// <summary>
/// A holiday with episodes made for it (see Catalog.API's HolidayApi).
/// </summary>
public record HolidaySummary(string Key, string Name, DateOnly Date, int DaysAway);
