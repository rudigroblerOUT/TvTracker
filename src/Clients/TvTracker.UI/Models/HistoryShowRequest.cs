namespace TvTracker.UI.Models;

/// <summary>
/// Bring your history: a show from an export to resolve, with the episode numbers watched.
/// </summary>
public record HistoryShowRequest(string Key, string? TvdbId, string? Title, int? Year, IReadOnlyList<HistoryEpisodeNumber> Episodes,
    string? ImdbId = null);
