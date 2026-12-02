namespace TvTracker.InsightsEngine;

/// <param name="PersonId">The catalog's id for the co-star, for linking to their page.</param>
public record CoStar(Guid PersonId, string Name, IReadOnlyList<PersonShow> SharedShows);
