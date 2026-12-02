namespace TvTracker.UI.Models;

/// <param name="LikeA">Where the show sits between the two, as a percentage like A.</param>
public record BlendMatch(ShowSummary Show, int Fit, int LikeA, IReadOnlyList<string> GenresFromA, IReadOnlyList<string> GenresFromB,
    IReadOnlyList<string> GenresFromBoth);
