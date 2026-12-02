namespace TvTracker.UI.Models;

/// <param name="Reasons">"new-season", "wikidata", "old".</param>
/// <param name="Prepared">The research assistant has gathered and drafted for it since the last save.</param>
public record RefreshShow(Guid ShowId, string Title, int Rank, int Version, DateTime SavedAtUtc, IReadOnlyList<string> Reasons, bool Prepared);
