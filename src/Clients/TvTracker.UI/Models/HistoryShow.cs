namespace TvTracker.UI.Models;

/// <param name="Outcome">"found", "imported", "not-found", "failed" or "later" (not reached; send again).</param>
public record HistoryShow(string Key, Guid? ShowId, string? Title, string? PosterUrl, string Outcome, IReadOnlyList<HistoryEpisode> Episodes);
