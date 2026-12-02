namespace TvTracker.UI.Models;

/// <param name="Number">How drafts and the insight cite it, while it's included.</param>
/// <param name="Mark">"essential" or "skippable".</param>
public record EpisodeNote(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, string Mark, string Reason, string SourceUrl,
    DateTime NotedAtUtc, string NotedBy);
