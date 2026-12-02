namespace TvTracker.UI.Models;

/// <param name="Value">0-1, between the trait's two ends.</param>
/// <param name="Label">The end it leans to; null in the middle.</param>
public record DnaTrait(string Key, double Value, string? Label, string Detail);
