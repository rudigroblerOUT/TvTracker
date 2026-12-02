namespace TvTracker.InsightsEngine;

/// <param name="Value">0-1, between the trait's two ends.</param>
/// <param name="Label">The end it leans to ("Hour-long episodes"); null in the middle.</param>
/// <param name="Detail">The fact behind it, e.g. "About 47 min an episode".</param>
public record DnaTrait(string Key, double Value, string? Label, string Detail);
