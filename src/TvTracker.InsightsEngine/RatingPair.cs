namespace TvTracker.InsightsEngine;

/// <param name="External">The catalog provider's rating (0-10), e.g. TVmaze's.</param>
/// <param name="Ours">Our users' average stars (1-5); null below the minimum number of ratings.</param>
/// <param name="OurCount">How many of our users rated it.</param>
public record RatingPair(double? External, double? Ours, int OurCount);
