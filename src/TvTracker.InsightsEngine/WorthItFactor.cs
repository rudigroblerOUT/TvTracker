namespace TvTracker.InsightsEngine;

/// <param name="Key">One of <see cref="WorthItFactors"/>.</param>
/// <param name="Points">What it adds to the rating (negative takes away).</param>
/// <param name="Text">The fact behind it, e.g. "Weaker from season 4, 61% of its running time".</param>
public record WorthItFactor(string Key, double Points, string Text);
