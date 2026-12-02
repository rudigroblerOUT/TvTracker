namespace TvTracker.InsightsEngine;

/// <param name="Shows">How many of their shows lean this way, of <paramref name="Of"/> with the trait.</param>
public record SignatureTrait(string Key, string Label, int Shows, int Of);
