namespace TvTracker.InsightsEngine;

/// <param name="Key">One of <see cref="ShowTags"/>.</param>
/// <param name="Detail">The facts behind it, e.g. "8 episodes a season · all 34 in 33 h".</param>
public record ShowTag(string Key, string Label, string Detail);
