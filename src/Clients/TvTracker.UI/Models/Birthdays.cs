namespace TvTracker.UI.Models;

/// <summary>
/// The catalog's actors born on one day of the year, best known first.
/// </summary>
public record Birthdays(DateOnly Date, IReadOnlyList<Birthday> People);
