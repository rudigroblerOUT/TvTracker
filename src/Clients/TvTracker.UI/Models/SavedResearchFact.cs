namespace TvTracker.UI.Models;

/// <param name="Source">The number of the source it came from, as the insight cites it; null when typed by hand.</param>
public record SavedResearchFact(string Key, string Label, string Kind, string Value, int? Source);
