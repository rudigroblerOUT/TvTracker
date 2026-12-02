namespace TvTracker.UI.Models;

/// <param name="Key">e.g. "bingeable", "drops-at-once", "fan-favorite".</param>
public record ShowTag(string Key, string Label, string Detail);
