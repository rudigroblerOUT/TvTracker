namespace TvTracker.InsightsEngine;

/// <param name="Source">"external" when ranked by the provider's ratings, "ours" when by our users'.</param>
public record SeasonHighlight(int Number, double Rating, string Source);
