namespace TvTracker.UI.Models;

/// <summary>
/// A shared show one of the two is too far ahead in to watch together tonight.
/// </summary>
public record ApartShow(Guid ShowId, string Title, string Ahead, int Gap);
