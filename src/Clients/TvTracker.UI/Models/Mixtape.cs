namespace TvTracker.UI.Models;

/// <summary>
/// A mixtape: three to five shows, and the shows that fit all of them.
/// </summary>
public record Mixtape(IReadOnlyList<ShowSummary> Shows, bool Indexed, IReadOnlyList<string> SharedGenres, IReadOnlyList<MixtapeMatch> Matches,
    bool Loose);
