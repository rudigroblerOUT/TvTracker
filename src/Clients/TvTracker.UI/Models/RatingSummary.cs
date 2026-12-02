namespace TvTracker.UI.Models;

public record RatingSummary(double Average, int Count, IReadOnlyList<int> Distribution);
