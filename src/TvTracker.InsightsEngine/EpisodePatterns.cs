namespace TvTracker.InsightsEngine;

/// <param name="Finales">Season finales against their season's average; null with no finished, rated season.</param>
/// <param name="SeasonBests">The best-rated episode of each season with rated episodes.</param>
/// <param name="Consistency">How much episode ratings vary; null below the minimum number of rated episodes.</param>
/// <param name="Arc">Where the show peaked and whether it declined after; null with fewer than three rated seasons.</param>
public record EpisodePatterns(FinaleStats? Finales, IReadOnlyList<SeasonBest> SeasonBests, Consistency? Consistency, Arc? Arc);
