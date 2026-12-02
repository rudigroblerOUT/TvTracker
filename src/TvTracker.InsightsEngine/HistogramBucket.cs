namespace TvTracker.InsightsEngine;

/// <param name="From">The bucket's lower bound, e.g. 7.5 for ratings from 7.5 up to 8.</param>
public record HistogramBucket(double From, int Count);
