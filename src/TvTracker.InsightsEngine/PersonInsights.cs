namespace TvTracker.InsightsEngine;

/// <summary>
/// Everything Analytics knows about one actor, from the catalog shows they're credited in.
/// </summary>
/// <param name="AverageShowRating">The provider's ratings of their shows, averaged; null when none are rated.</param>
/// <param name="FirstYear">The year the earliest of their shows first aired.</param>
/// <param name="LastYear">The year the latest episode of their shows aired.</param>
/// <param name="FrequentCoStars">Actors credited in at least two of the same shows, most shared first.</param>
/// <param name="Followers">Our users following at least one of their shows; null below the minimum number.</param>
public record PersonInsights(
    Guid PersonId,
    string Name,
    DateTime ComputedAtUtc,
    int ShowCount,
    double? AverageShowRating,
    PersonShow? BestShow,
    int? FirstYear,
    int? LastYear,
    IReadOnlyList<CoStar> FrequentCoStars,
    int? Followers);
